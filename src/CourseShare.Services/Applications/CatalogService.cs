using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using CourseShare.Services.Caching;
using CourseShare.Services.Consts;
using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Course;
using CourseShare.Services.Enums;
using CourseShare.Services.Models.Criterias;
using CourseShare.Services.Repositories;
using CourseShare.Services.Utils;
using CourseShare.Services.ViewModels;
using CourseShare.Services.ViewModels.Clients._CourseViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.Applications;

public class CatalogService : ICatalogService
{
    private const int HomeSectionSize = 8;
    private const int InstructorCourseLimit = 100;
    private const int FilterHashLength = 16;
    private const string CourseNotFoundMessage = "Không tìm thấy khóa học.";
    private const string AdminBasePath = "/admin";
    private const string InstructorBasePath = "/instructor";
    private const string CourseListUrl = "/course";
    private const string NoPublishedCourseMessage = "Chưa có khóa học nào được xuất bản.";

    private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");

    private readonly ICourseRepository _courseRepository;
    private readonly ILessonRepository _lessonRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICategoryService _categoryService;
    private readonly ICatalogCache _catalogCache;

    public CatalogService(ICourseRepository courseRepository, ILessonRepository lessonRepository,
        IEnrollmentRepository enrollmentRepository, IUserRepository userRepository, ICategoryService categoryService,
        ICatalogCache catalogCache)
    {
        _courseRepository = courseRepository;
        _lessonRepository = lessonRepository;
        _enrollmentRepository = enrollmentRepository;
        _userRepository = userRepository;
        _categoryService = categoryService;
        _catalogCache = catalogCache;
    }

    public async Task<HomePage> GetHomeAsync(IReadOnlyList<Guid> recentlyViewedCourseIds)
    {
        var sections = await GetHomeSectionsAsync();
        var categories = await _categoryService.GetAllAsync();
        var recentlyViewedCourses = await LoadRecentlyViewedAsync(recentlyViewedCourseIds);
        var emptyCatalog = CreateEmptyState(NoPublishedCourseMessage, "Xem danh sách khóa học", CourseListUrl);

        var homePage = new HomePage
        {
            PublishedCourseCount = sections.PublishedCourseCount,
            Categories = categories.Where(category => category.PublishedCourseCount > 0).ToList(),
            NewestCourses = CreateCourseGrid(sections.NewestCourses, emptyCatalog),
            PopularCourses = CreateCourseGrid(sections.PopularCourses, emptyCatalog),
            RecentlyViewedCourses = CreateCourseGrid(recentlyViewedCourses, emptyCatalog)
        };
        return homePage;
    }

    public async Task<CatalogFilter> GetFilterAsync()
    {
        var categoryOptions = await _categoryService.GetSelectListAsync(null);
        var allCategoriesOption = new SelectListItem("Tất cả danh mục", string.Empty);
        categoryOptions.Insert(0, allCategoriesOption);

        var levelOptions = EnumHelper.ToSelectList<CourseLevel>();
        var allLevelsOption = new SelectListItem("Mọi trình độ", string.Empty);
        levelOptions.Insert(0, allLevelsOption);

        var sortOptions = EnumHelper.ToSelectList<CourseSortOrder>()
            .Where(option => option.Value != nameof(CourseSortOrder.RecentlyUpdated))
            .ToList();

        var filter = new CatalogFilter
        {
            CategoryOptions = categoryOptions,
            LevelOptions = levelOptions,
            SortOptions = sortOptions
        };
        return filter;
    }

    public async Task<IResultData<CourseCardList>> GetListAsync(GetListCatalogCourse query)
    {
        var criteria = CreateCatalogCriteria(query);
        if (criteria.Page > CacheDurations.CoursesListHighestCachedPage)
        {
            var uncachedList = await LoadCourseCardsAsync(criteria);
            return ResultData<CourseCardList>.SuccessData(uncachedList);
        }

        var filterHash = HashCriteria(criteria);
        var cacheEntry = CacheEntry.CourseList(filterHash);
        if (_catalogCache.TryGetValue(cacheEntry, out CourseCardList? cachedList))
        {
            return ResultData<CourseCardList>.SuccessData(cachedList);
        }

        var courseCardList = await LoadCourseCardsAsync(criteria);
        _catalogCache.Set(cacheEntry, courseCardList);
        return ResultData<CourseCardList>.SuccessData(courseCardList);
    }

    public async Task<IResultData<CourseDetailPage>> GetDetailAsync(string slug, Guid? userId, bool isAdmin, bool isStudent)
    {
        var detail = await GetCourseDetailAsync(slug);
        if (detail is null)
        {
            return ResultData<CourseDetailPage>.NotFound(CourseNotFoundMessage);
        }

        var canManage = isAdmin || detail.InstructorId == userId;
        if (detail.Status != CourseStatus.Published && !canManage)
        {
            return ResultData<CourseDetailPage>.NotFound(CourseNotFoundMessage);
        }

        var viewer = await CreateViewerStateAsync(detail, userId, isAdmin, isStudent, canManage);
        var detailPage = new CourseDetailPage
        {
            Course = detail,
            Viewer = viewer
        };
        return ResultData<CourseDetailPage>.SuccessData(detailPage);
    }

    public async Task<IResultData<InstructorDetail>> GetInstructorAsync(Guid instructorId)
    {
        var instructor = await _userRepository.GetInRolesAsync(instructorId, RoleConst.CourseOwners);
        if (instructor is null)
        {
            return ResultData<InstructorDetail>.NotFound("Không tìm thấy giảng viên.");
        }

        var criteria = new GetListCourseCriteria
        {
            InstructorId = instructorId,
            Status = CourseStatus.Published,
            RowsPerPage = InstructorCourseLimit
        };
        var pagedCourses = await _courseRepository.GetListAsync(criteria);
        var courses = pagedCourses.Items.Select(ToCardItem).ToList();
        var emptyState = CreateEmptyState("Giảng viên chưa có khóa học nào được xuất bản.", "Xem các khóa học khác", CourseListUrl);

        var instructorDetail = new InstructorDetail
        {
            InstructorId = instructor.UserId,
            FullName = instructor.FullName,
            Bio = instructor.Bio,
            AvatarUrl = MediaUrls.ForAvatar(instructor.UserId, instructor.AvatarPath),
            CourseCount = courses.Count,
            CourseGrid = CreateCourseGrid(courses, emptyState)
        };
        return ResultData<InstructorDetail>.SuccessData(instructorDetail);
    }

    private async Task<HomeSections> GetHomeSectionsAsync()
    {
        var cacheEntry = CacheEntry.Home();
        if (_catalogCache.TryGetValue(cacheEntry, out HomeSections? cachedSections))
        {
            return cachedSections;
        }

        var newestCourses = await LoadSectionAsync(CourseSortOrder.Newest);
        var popularCourses = await LoadSectionAsync(CourseSortOrder.MostPopular);
        var sections = new HomeSections
        {
            PublishedCourseCount = newestCourses.TotalCount,
            NewestCourses = newestCourses.Items.Select(ToCardItem).ToList(),
            PopularCourses = popularCourses.Items.Select(ToCardItem).ToList()
        };

        _catalogCache.Set(cacheEntry, sections);
        return sections;
    }

    private async Task<CourseDetail?> GetCourseDetailAsync(string slug)
    {
        var cacheEntry = CacheEntry.CourseDetail(slug);
        if (_catalogCache.TryGetValue(cacheEntry, out CourseDetail? cachedDetail))
        {
            return cachedDetail;
        }

        var detail = await LoadCourseDetailAsync(slug);
        if (detail is not null)
        {
            _catalogCache.Set(cacheEntry, detail);
        }

        return detail;
    }

    private async Task<CourseViewerState> CreateViewerStateAsync(CourseDetail detail, Guid? userId, bool isAdmin,
        bool isStudent, bool canManage)
    {
        var isEnrolled = false;
        var hasStartedLearning = false;
        if (userId.HasValue)
        {
            var enrollment = await _enrollmentRepository.GetAsync(userId.Value, detail.CourseId);
            isEnrolled = enrollment is not null;
            hasStartedLearning = enrollment?.LastAccessedLessonId is not null;
        }

        var viewer = new CourseViewerState
        {
            IsAuthenticated = userId.HasValue,
            IsStudent = isStudent,
            IsEnrolled = isEnrolled,
            HasStartedLearning = hasStartedLearning,
            CanManage = canManage,
            ManagementBasePath = isAdmin ? AdminBasePath : InstructorBasePath
        };
        return viewer;
    }

    private async Task<PagedResult<CourseItem>> LoadSectionAsync(CourseSortOrder sortOrder)
    {
        var criteria = new GetListCourseCriteria
        {
            Status = CourseStatus.Published,
            SortOrder = sortOrder,
            RowsPerPage = HomeSectionSize
        };
        return await _courseRepository.GetListAsync(criteria);
    }

    private async Task<List<CourseCardViewItem>> LoadRecentlyViewedAsync(IReadOnlyList<Guid> courseIds)
    {
        if (courseIds.Count == 0)
        {
            return new List<CourseCardViewItem>();
        }

        var courseIdList = courseIds.ToList();
        var courses = await _courseRepository.GetPublishedByIdsAsync(courseIdList);
        return courses
            .OrderBy(course => IndexOf(courseIds, course.CourseId))
            .Select(ToCardItem)
            .ToList();
    }

    private async Task<CourseCardList> LoadCourseCardsAsync(GetListCourseCriteria criteria)
    {
        var pagedCourses = await _courseRepository.GetListAsync(criteria);
        var courses = pagedCourses.Items.Select(ToCardItem).ToList();
        var hasFilter = criteria.Keyword is not null || criteria.CategoryId.HasValue || criteria.Level.HasValue;
        var emptyState = CreateListEmptyState(hasFilter);

        var courseCardList = new CourseCardList
        {
            Grid = CreateCourseGrid(courses, emptyState),
            Paging = pagedCourses.ToPaging(),
            Summary = CreateListSummary(pagedCourses.TotalCount)
        };
        return courseCardList;
    }

    private async Task<CourseDetail?> LoadCourseDetailAsync(string slug)
    {
        var course = await _courseRepository.GetDetailBySlugAsync(slug);
        if (course is null)
        {
            return null;
        }

        var lessons = await _lessonRepository.GetListByCourseAsync(course.CourseId);
        var lessonOutlines = lessons
            .Select(lesson => new CourseLessonOutline
            {
                LessonId = lesson.LessonId,
                Title = lesson.Title,
                DurationSeconds = lesson.DurationSeconds,
                IsPreview = lesson.IsPreview
            })
            .ToList();

        var detail = new CourseDetail
        {
            CourseId = course.CourseId,
            Title = course.Title,
            Slug = course.Slug,
            ShortDescription = course.ShortDescription,
            Description = course.Description,
            ThumbnailUrl = MediaUrls.ForThumbnail(course.CourseId, course.ThumbnailPath),
            Level = course.Level,
            Status = course.Status,
            CategoryName = course.CategoryName,
            InstructorId = course.InstructorId,
            InstructorName = course.InstructorName,
            InstructorBio = course.InstructorBio,
            InstructorAvatarUrl = MediaUrls.ForAvatar(course.InstructorId, course.InstructorAvatarPath),
            LessonCount = course.LessonCount,
            TotalDurationSeconds = course.TotalDurationSeconds,
            EnrollmentCount = course.EnrollmentCount,
            PublishedDate = course.PublishedDate,
            Lessons = lessonOutlines
        };
        return detail;
    }

    private static GetListCourseCriteria CreateCatalogCriteria(GetListCatalogCourse query)
    {
        var sortOrder = query.SortOrder;
        if (sortOrder == CourseSortOrder.RecentlyUpdated)
        {
            sortOrder = CourseSortOrder.Newest;
        }

        var criteria = new GetListCourseCriteria
        {
            Keyword = query.Keyword.TrimToNull(),
            CategoryId = query.CategoryId,
            Level = query.Level,
            Status = CourseStatus.Published,
            SortOrder = sortOrder,
            Page = Paging.NormalizePage(query.Page),
            RowsPerPage = GetListCatalogCourse.RowsPerPage
        };
        return criteria;
    }

    private static EmptyStateViewItem CreateListEmptyState(bool hasFilter)
    {
        if (hasFilter)
        {
            return CreateEmptyState("Không tìm thấy khóa học nào. Thử bỏ bớt bộ lọc hoặc dùng từ khóa khác.",
                "Xem tất cả khóa học", CourseListUrl);
        }

        return CreateEmptyState(NoPublishedCourseMessage, null, null);
    }

    private static string CreateListSummary(int totalCount)
    {
        if (totalCount == 0)
        {
            return "Không có khóa học phù hợp.";
        }

        var formattedCount = totalCount.ToString("N0", VietnameseCulture);
        return $"{formattedCount} khóa học";
    }

    private static EmptyStateViewItem CreateEmptyState(string message, string? actionText, string? actionUrl)
    {
        var emptyState = new EmptyStateViewItem
        {
            Message = message,
            ActionText = actionText,
            ActionUrl = actionUrl
        };
        return emptyState;
    }

    private static CourseGrid CreateCourseGrid(List<CourseCardViewItem> courses, EmptyStateViewItem emptyState)
    {
        var courseGrid = new CourseGrid
        {
            Courses = courses,
            EmptyState = emptyState
        };
        return courseGrid;
    }

    private static int IndexOf(IReadOnlyList<Guid> courseIds, Guid courseId)
    {
        for (var index = 0; index < courseIds.Count; index++)
        {
            if (courseIds[index] == courseId)
            {
                return index;
            }
        }

        return int.MaxValue;
    }

    private static string HashCriteria(GetListCourseCriteria criteria)
    {
        var normalized = string.Join('|',
            criteria.Keyword?.ToLowerInvariant() ?? string.Empty,
            criteria.CategoryId?.ToString() ?? string.Empty,
            criteria.Level?.ToString() ?? string.Empty,
            criteria.SortOrder.ToString(),
            criteria.Page.ToString());

        var normalizedBytes = Encoding.UTF8.GetBytes(normalized);
        var hashBytes = SHA256.HashData(normalizedBytes);
        var hashText = Convert.ToHexString(hashBytes);
        return hashText[..FilterHashLength];
    }

    private static CourseCardViewItem ToCardItem(CourseItem course)
    {
        var cardItem = new CourseCardViewItem
        {
            CourseId = course.CourseId,
            Title = course.Title,
            Slug = course.Slug,
            ThumbnailUrl = MediaUrls.ForThumbnail(course.CourseId, course.ThumbnailPath),
            CategoryName = course.CategoryName,
            InstructorName = course.InstructorName,
            Level = course.Level,
            LessonCount = course.LessonCount,
            TotalDurationSeconds = course.TotalDurationSeconds,
            EnrollmentCount = course.EnrollmentCount
        };
        return cardItem;
    }

    private sealed class HomeSections
    {
        public int PublishedCourseCount { get; init; }
        public List<CourseCardViewItem> NewestCourses { get; init; } = new();
        public List<CourseCardViewItem> PopularCourses { get; init; } = new();
    }
}
