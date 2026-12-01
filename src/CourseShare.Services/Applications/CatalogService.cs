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

    public async Task<HomePage> GetHomeAsync(IReadOnlyList<Guid> recentlyViewedCourseIds, CancellationToken cancellationToken)
    {
        var sections = await _catalogCache.GetOrCreateAsync(CacheEntry.Home(), () => LoadHomeSectionsAsync(cancellationToken));
        var categories = await _categoryService.GetAllAsync(cancellationToken);
        var recentlyViewedCourses = await LoadRecentlyViewedAsync(recentlyViewedCourseIds, cancellationToken);

        return new HomePage
        {
            PublishedCourseCount = sections.PublishedCourseCount,
            Categories = categories.Where(category => category.PublishedCourseCount > 0).ToList(),
            NewestCourses = sections.NewestCourses,
            PopularCourses = sections.PopularCourses,
            RecentlyViewedCourses = recentlyViewedCourses
        };
    }

    public async Task<CatalogFilter> GetFilterAsync(CancellationToken cancellationToken)
    {
        var categoryOptions = await _categoryService.GetSelectListAsync(null, cancellationToken);
        categoryOptions.Insert(0, new SelectListItem("Tất cả danh mục", string.Empty));

        var levelOptions = EnumHelper.ToSelectList<CourseLevel>();
        levelOptions.Insert(0, new SelectListItem("Mọi trình độ", string.Empty));

        var sortOptions = EnumHelper.ToSelectList<CourseSortOrder>()
            .Where(option => option.Value != nameof(CourseSortOrder.RecentlyUpdated))
            .ToList();

        return new CatalogFilter
        {
            CategoryOptions = categoryOptions,
            LevelOptions = levelOptions,
            SortOptions = sortOptions
        };
    }

    public Task<IResultData<CourseCardList>> GetListAsync(GetListCatalogCourse query, CancellationToken cancellationToken)
    {
        var criteria = new GetListCourseCriteria
        {
            Keyword = query.Keyword.TrimToNull(),
            CategoryId = query.CategoryId,
            Level = query.Level,
            Status = CourseStatus.Published,
            SortOrder = query.SortOrder == CourseSortOrder.RecentlyUpdated ? CourseSortOrder.Newest : query.SortOrder,
            Page = Paging.NormalizePage(query.Page),
            RowsPerPage = GetListCatalogCourse.RowsPerPage
        };

        if (criteria.Page > CacheDurations.CoursesListHighestCachedPage)
        {
            return LoadCourseCardsAsync(criteria, cancellationToken);
        }

        return _catalogCache.GetOrCreateAsync(CacheEntry.CourseList(HashCriteria(criteria)),
            () => LoadCourseCardsAsync(criteria, cancellationToken));
    }

    public async Task<IResultData<CourseDetailPage>> GetDetailAsync(string slug, Guid? userId, bool isAdmin, bool isStudent,
        CancellationToken cancellationToken)
    {
        var detail = await _catalogCache.GetOrCreateAsync(CacheEntry.CourseDetail(slug),
            () => LoadCourseDetailAsync(slug, cancellationToken));

        var canManage = detail is not null && (isAdmin || detail.InstructorId == userId);
        if (detail is null || (detail.Status != CourseStatus.Published && !canManage))
        {
            return ResultData<CourseDetailPage>.From(Result.NotFound(CourseNotFoundMessage));
        }

        var enrollment = userId.HasValue
            ? await _enrollmentRepository.GetAsync(userId.Value, detail.CourseId, cancellationToken)
            : null;

        return ResultData<CourseDetailPage>.SuccessData(new CourseDetailPage
        {
            Course = detail,
            Viewer = new CourseViewerState
            {
                IsAuthenticated = userId.HasValue,
                IsStudent = isStudent,
                IsEnrolled = enrollment is not null,
                HasStartedLearning = enrollment?.LastAccessedLessonId is not null,
                CanManage = canManage,
                ManagementBasePath = isAdmin ? AdminBasePath : InstructorBasePath
            }
        });
    }

    public async Task<IResultData<InstructorDetail>> GetInstructorAsync(Guid instructorId, CancellationToken cancellationToken)
    {
        var instructor = await _userRepository.GetInRolesAsync(instructorId, RoleConst.CourseOwners, cancellationToken);
        if (instructor is null)
        {
            return ResultData<InstructorDetail>.From(Result.NotFound("Không tìm thấy giảng viên."));
        }

        var criteria = new GetListCourseCriteria
        {
            InstructorId = instructorId,
            Status = CourseStatus.Published,
            RowsPerPage = InstructorCourseLimit
        };
        var courses = await _courseRepository.GetListAsync(criteria, cancellationToken);

        return ResultData<InstructorDetail>.SuccessData(new InstructorDetail
        {
            InstructorId = instructor.UserId,
            FullName = instructor.FullName,
            Bio = instructor.Bio,
            AvatarUrl = MediaUrls.ForAvatar(instructor.UserId, instructor.AvatarPath),
            Courses = courses.Items.Select(ToCardItem).ToList()
        });
    }

    private async Task<HomeSections> LoadHomeSectionsAsync(CancellationToken cancellationToken)
    {
        var newestCourses = await LoadSectionAsync(CourseSortOrder.Newest, cancellationToken);
        var popularCourses = await LoadSectionAsync(CourseSortOrder.MostPopular, cancellationToken);

        return new HomeSections(newestCourses.TotalCount,
            newestCourses.Items.Select(ToCardItem).ToList(),
            popularCourses.Items.Select(ToCardItem).ToList());
    }

    private Task<PagedResult<CourseItem>> LoadSectionAsync(CourseSortOrder sortOrder, CancellationToken cancellationToken) =>
        _courseRepository.GetListAsync(new GetListCourseCriteria
        {
            Status = CourseStatus.Published,
            SortOrder = sortOrder,
            RowsPerPage = HomeSectionSize
        }, cancellationToken);

    private async Task<List<CourseCardViewItem>> LoadRecentlyViewedAsync(IReadOnlyList<Guid> courseIds,
        CancellationToken cancellationToken)
    {
        if (courseIds.Count == 0)
        {
            return new List<CourseCardViewItem>();
        }

        var courses = await _courseRepository.GetPublishedByIdsAsync(courseIds.ToList(), cancellationToken);
        return courses
            .OrderBy(course => IndexOf(courseIds, course.CourseId))
            .Select(ToCardItem)
            .ToList();
    }

    private async Task<IResultData<CourseCardList>> LoadCourseCardsAsync(GetListCourseCriteria criteria,
        CancellationToken cancellationToken)
    {
        var pagedCourses = await _courseRepository.GetListAsync(criteria, cancellationToken);
        return ResultData<CourseCardList>.SuccessData(new CourseCardList
        {
            Items = pagedCourses.Items.Select(ToCardItem).ToList(),
            Paging = pagedCourses.ToPaging(),
            HasFilter = criteria.Keyword is not null || criteria.CategoryId.HasValue || criteria.Level.HasValue
        });
    }

    private async Task<CourseDetail?> LoadCourseDetailAsync(string slug, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetDetailBySlugAsync(slug, cancellationToken);
        if (course is null)
        {
            return null;
        }

        var lessons = await _lessonRepository.GetListByCourseAsync(course.CourseId, cancellationToken);
        return new CourseDetail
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
            Lessons = lessons.Select(lesson => new CourseLessonOutline
            {
                LessonId = lesson.LessonId,
                Title = lesson.Title,
                DurationSeconds = lesson.DurationSeconds,
                IsPreview = lesson.IsPreview
            }).ToList()
        };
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

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)))[..FilterHashLength];
    }

    private static CourseCardViewItem ToCardItem(CourseItem course) =>
        new()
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

    private sealed record HomeSections(
        int PublishedCourseCount,
        List<CourseCardViewItem> NewestCourses,
        List<CourseCardViewItem> PopularCourses);
}
