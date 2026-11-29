using System.Security.Cryptography;
using System.Text;
using CourseShare.Domain.Common;
using CourseShare.Domain.Data;
using CourseShare.Domain.Enums;
using CourseShare.Service.Access;
using CourseShare.Service.Caching;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Courses;
using CourseShare.Service.Implementations.Queries;
using CourseShare.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Service.Implementations;

public sealed class CourseCatalogService : ICourseCatalogService
{
    private const int PageSize = 12;
    private const int HomeSectionSize = 8;
    private const string CourseNotFoundMessage = "Không tìm thấy khóa học.";

    private static readonly string[] InstructorRoles = { Roles.Instructor, Roles.Admin };

    private readonly AppDbContext _dbContext;
    private readonly ICurrentUser _currentUser;
    private readonly CourseAccessPolicy _accessPolicy;
    private readonly ICategoryService _categoryService;
    private readonly ICatalogCache _catalogCache;

    public CourseCatalogService(AppDbContext dbContext, ICurrentUser currentUser, CourseAccessPolicy accessPolicy,
        ICategoryService categoryService, ICatalogCache catalogCache)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _accessPolicy = accessPolicy;
        _categoryService = categoryService;
        _catalogCache = catalogCache;
    }

    public async Task<HomePage> GetHomePageAsync(IReadOnlyList<int> recentlyViewedCourseIds, CancellationToken cancellationToken)
    {
        var sections = await _catalogCache.GetOrCreateAsync(CacheEntry.Home(), () => LoadHomeSectionsAsync(cancellationToken));
        var categories = await _categoryService.GetPublicCategoriesAsync(cancellationToken);
        var recentlyViewedCourses = await LoadRecentlyViewedAsync(recentlyViewedCourseIds, cancellationToken);

        return new HomePage(
            sections.PublishedCourseCount,
            categories,
            sections.NewestCourses,
            sections.PopularCourses,
            recentlyViewedCourses);
    }

    public Task<PagedResult<CourseCard>> SearchAsync(CourseSearchQuery query, CancellationToken cancellationToken)
    {
        var normalizedQuery = query with
        {
            Keyword = string.IsNullOrWhiteSpace(query.Keyword) ? null : query.Keyword.Trim(),
            Page = PagedResult<CourseCard>.NormalizePage(query.Page)
        };

        if (normalizedQuery.Page > CacheDurations.CoursesListHighestCachedPage)
        {
            return LoadSearchResultsAsync(normalizedQuery, cancellationToken);
        }

        var cacheEntry = CacheEntry.CourseList(HashQuery(normalizedQuery));
        return _catalogCache.GetOrCreateAsync(cacheEntry, () => LoadSearchResultsAsync(normalizedQuery, cancellationToken));
    }

    public async Task<Result<CourseDetailView>> GetCourseDetailAsync(string slug, CancellationToken cancellationToken)
    {
        var detail = await _catalogCache.GetOrCreateAsync(
            CacheEntry.CourseDetail(slug), () => LoadCourseDetailAsync(slug, cancellationToken));

        if (detail is null || !_accessPolicy.CanView(detail.Status, detail.InstructorId))
        {
            return Result<CourseDetailView>.From(Result.NotFound(CourseNotFoundMessage));
        }

        var viewer = await BuildViewerStateAsync(detail, cancellationToken);
        return Result<CourseDetailView>.Success(new CourseDetailView(detail, viewer));
    }

    public async Task<Result<InstructorProfile>> GetInstructorProfileAsync(string instructorId, CancellationToken cancellationToken)
    {
        var instructor = await _dbContext.Users.AsNoTracking()
            .Where(user => user.Id == instructorId)
            .Where(user => _dbContext.UserRoles.Any(userRole => userRole.UserId == user.Id &&
                _dbContext.Roles.Any(role => role.Id == userRole.RoleId && InstructorRoles.Contains(role.Name!))))
            .Select(user => new { user.Id, user.FullName, user.Bio, user.AvatarPath })
            .FirstOrDefaultAsync(cancellationToken);

        if (instructor is null)
        {
            return Result<InstructorProfile>.From(Result.NotFound("Không tìm thấy giảng viên."));
        }

        var courses = await _dbContext.PublishedCourses()
            .Where(course => course.InstructorId == instructorId)
            .ApplySortOrder(CourseSortOrder.Newest)
            .SelectCards(_dbContext)
            .ToListAsync(cancellationToken);

        var profile = new InstructorProfile(
            instructor.Id, instructor.FullName, instructor.Bio, MediaUrls.ForImage(instructor.AvatarPath), courses);
        return Result<InstructorProfile>.Success(profile);
    }

    private async Task<HomeSections> LoadHomeSectionsAsync(CancellationToken cancellationToken)
    {
        var publishedCourseCount = await _dbContext.PublishedCourses().CountAsync(cancellationToken);
        var newestCourses = await LoadSectionAsync(CourseSortOrder.Newest, cancellationToken);
        var popularCourses = await LoadSectionAsync(CourseSortOrder.MostPopular, cancellationToken);

        return new HomeSections(publishedCourseCount, newestCourses, popularCourses);
    }

    private async Task<IReadOnlyList<CourseCard>> LoadSectionAsync(CourseSortOrder sortOrder, CancellationToken cancellationToken) =>
        await _dbContext.PublishedCourses()
            .ApplySortOrder(sortOrder)
            .Take(HomeSectionSize)
            .SelectCards(_dbContext)
            .ToListAsync(cancellationToken);

    private async Task<IReadOnlyList<CourseCard>> LoadRecentlyViewedAsync(IReadOnlyList<int> courseIds,
        CancellationToken cancellationToken)
    {
        if (courseIds.Count == 0)
        {
            return Array.Empty<CourseCard>();
        }

        var courses = await _dbContext.PublishedCourses()
            .Where(course => courseIds.Contains(course.Id))
            .SelectCards(_dbContext)
            .ToListAsync(cancellationToken);

        return courses.OrderBy(course => IndexOf(courseIds, course.Id)).ToList();
    }

    private async Task<PagedResult<CourseCard>> LoadSearchResultsAsync(CourseSearchQuery query, CancellationToken cancellationToken)
    {
        var courses = _dbContext.PublishedCourses().AsNoTracking();

        if (query.Keyword is not null)
        {
            courses = courses.Where(course => course.Title.Contains(query.Keyword) || course.ShortDescription.Contains(query.Keyword));
        }

        if (query.CategoryId.HasValue)
        {
            courses = courses.Where(course => course.CategoryId == query.CategoryId.Value);
        }

        if (query.Level.HasValue)
        {
            courses = courses.Where(course => course.Level == query.Level.Value);
        }

        var totalCount = await courses.CountAsync(cancellationToken);
        var items = await courses
            .ApplySortOrder(query.SortOrder)
            .Skip((query.Page - 1) * PageSize)
            .Take(PageSize)
            .SelectCards(_dbContext)
            .ToListAsync(cancellationToken);

        return new PagedResult<CourseCard>(items, totalCount, query.Page, PageSize);
    }

    private async Task<CourseDetail?> LoadCourseDetailAsync(string slug, CancellationToken cancellationToken)
    {
        var course = await (
                from candidate in _dbContext.Courses.AsNoTracking()
                where candidate.Slug == slug
                join category in _dbContext.Categories on candidate.CategoryId equals category.Id
                join instructor in _dbContext.Users on candidate.InstructorId equals instructor.Id
                select new { Course = candidate, CategoryName = category.Name, instructor.FullName, instructor.Bio })
            .FirstOrDefaultAsync(cancellationToken);

        if (course is null)
        {
            return null;
        }

        var lessons = await _dbContext.Lessons.AsNoTracking()
            .Where(lesson => lesson.CourseId == course.Course.Id)
            .OrderBy(lesson => lesson.OrderIndex)
            .Select(lesson => new CourseLessonOutline(lesson.Id, lesson.Title, lesson.DurationSeconds, lesson.IsPreview))
            .ToListAsync(cancellationToken);

        return new CourseDetail(
            course.Course.Id,
            course.Course.Title,
            course.Course.Slug,
            course.Course.ShortDescription,
            course.Course.Description,
            MediaUrls.ForImage(course.Course.ThumbnailPath),
            course.Course.Level,
            course.Course.Status,
            course.Course.CategoryId,
            course.CategoryName,
            course.Course.InstructorId,
            course.FullName,
            course.Bio,
            course.Course.LessonCount,
            course.Course.TotalDurationSeconds,
            course.Course.EnrollmentCount,
            course.Course.PublishedAt,
            lessons);
    }

    private async Task<CourseViewerState> BuildViewerStateAsync(CourseDetail detail, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        var enrollment = userId is null
            ? null
            : await _dbContext.Enrollments.AsNoTracking()
                .Where(candidate => candidate.UserId == userId && candidate.CourseId == detail.Id)
                .Select(candidate => new { candidate.LastAccessedLessonId })
                .FirstOrDefaultAsync(cancellationToken);

        return new CourseViewerState(
            _currentUser.IsAuthenticated,
            _currentUser.IsStudent,
            enrollment is not null,
            enrollment?.LastAccessedLessonId is not null,
            _accessPolicy.CanManage(detail.InstructorId));
    }

    private static int IndexOf(IReadOnlyList<int> courseIds, int courseId)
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

    private static string HashQuery(CourseSearchQuery query)
    {
        var normalized = string.Join('|',
            query.Keyword?.ToLowerInvariant() ?? string.Empty,
            query.CategoryId?.ToString() ?? string.Empty,
            query.Level?.ToString() ?? string.Empty,
            query.SortOrder.ToString(),
            query.Page.ToString());

        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexString(hashBytes)[..16];
    }

    private sealed record HomeSections(
        int PublishedCourseCount,
        IReadOnlyList<CourseCard> NewestCourses,
        IReadOnlyList<CourseCard> PopularCourses);
}
