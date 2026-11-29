using CourseShare.Domain.Common;
using CourseShare.Domain.Data;
using CourseShare.Domain.Entities;
using CourseShare.Domain.Enums;
using CourseShare.Service.Access;
using CourseShare.Service.Caching;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Courses;
using CourseShare.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Service.Implementations;

public sealed class CourseManagementService : ICourseManagementService
{
    private const int PageSize = 20;
    private const int SlugMaximumLength = 220;
    private const string CourseNotFoundMessage = "Không tìm thấy khóa học.";

    private static readonly string[] InstructorRoles = { Roles.Instructor, Roles.Admin };

    private readonly AppDbContext _dbContext;
    private readonly ICurrentUser _currentUser;
    private readonly CourseAccessPolicy _accessPolicy;
    private readonly IFileStorageService _fileStorage;
    private readonly ICatalogCache _catalogCache;
    private readonly TimeProvider _timeProvider;

    public CourseManagementService(AppDbContext dbContext, ICurrentUser currentUser, CourseAccessPolicy accessPolicy,
        IFileStorageService fileStorage, ICatalogCache catalogCache, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _accessPolicy = accessPolicy;
        _fileStorage = fileStorage;
        _catalogCache = catalogCache;
        _timeProvider = timeProvider;
    }

    public async Task<PagedResult<ManagedCourseItem>> GetCoursesAsync(ManagedCourseQuery query, CancellationToken cancellationToken)
    {
        var courses = FilterCourses(query);
        var page = PagedResult<ManagedCourseItem>.NormalizePage(query.Page);
        var totalCount = await courses.CountAsync(cancellationToken);

        var items = await (
                from course in courses
                join category in _dbContext.Categories on course.CategoryId equals category.Id
                join instructor in _dbContext.Users on course.InstructorId equals instructor.Id
                orderby course.UpdatedAt descending
                select new ManagedCourseItem(
                    course.Id,
                    course.Title,
                    course.Slug,
                    course.ThumbnailPath == null ? null : MediaUrls.MediaPrefix + course.ThumbnailPath,
                    category.Name,
                    instructor.FullName,
                    course.Status,
                    course.LessonCount,
                    course.EnrollmentCount,
                    course.UpdatedAt))
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ManagedCourseItem>(items, totalCount, page, PageSize);
    }

    public async Task<Result<CourseEditModel>> GetCourseAsync(int courseId, CancellationToken cancellationToken)
    {
        var course = await _dbContext.Courses.AsNoTracking()
            .FirstOrDefaultAsync(existing => existing.Id == courseId, cancellationToken);

        var access = CheckAccess(course);
        return access.Succeeded ? Result<CourseEditModel>.Success(ToEditModel(course!)) : Result<CourseEditModel>.From(access);
    }

    public async Task<Result<CourseEditModel>> CreateAsync(CourseInput input, CancellationToken cancellationToken)
    {
        var instructorResult = await ResolveInstructorIdAsync(input.InstructorId, fallbackInstructorId: _currentUser.UserId, cancellationToken);
        if (!instructorResult.Succeeded)
        {
            return Result<CourseEditModel>.From(instructorResult);
        }

        var categoryCheck = await CheckCategoryExistsAsync(input.CategoryId, cancellationToken);
        if (!categoryCheck.Succeeded)
        {
            return Result<CourseEditModel>.From(categoryCheck);
        }

        var thumbnailResult = await SaveThumbnailAsync(input, cancellationToken);
        if (!thumbnailResult.Succeeded)
        {
            return Result<CourseEditModel>.From(thumbnailResult);
        }

        var title = input.Title.Trim();
        var course = new Course
        {
            Title = title,
            Slug = await GenerateUniqueSlugAsync(title),
            InstructorId = instructorResult.Value!,
            Status = CourseStatus.Draft,
            ThumbnailPath = thumbnailResult.Value
        };
        ApplyInput(course, input);

        _dbContext.Courses.Add(course);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _catalogCache.InvalidateCategories();

        return Result<CourseEditModel>.Success(ToEditModel(course), "Đã tạo khóa học.");
    }

    public async Task<Result<CourseEditModel>> UpdateAsync(int courseId, CourseInput input, CancellationToken cancellationToken)
    {
        var course = await _dbContext.Courses.FirstOrDefaultAsync(existing => existing.Id == courseId, cancellationToken);
        var access = CheckAccess(course);
        if (!access.Succeeded)
        {
            return Result<CourseEditModel>.From(access);
        }

        var instructorResult = await ResolveInstructorIdAsync(input.InstructorId, course!.InstructorId, cancellationToken);
        if (!instructorResult.Succeeded)
        {
            return Result<CourseEditModel>.From(instructorResult);
        }

        var categoryCheck = await CheckCategoryExistsAsync(input.CategoryId, cancellationToken);
        if (!categoryCheck.Succeeded)
        {
            return Result<CourseEditModel>.From(categoryCheck);
        }

        var thumbnailResult = await SaveThumbnailAsync(input, cancellationToken);
        if (!thumbnailResult.Succeeded)
        {
            return Result<CourseEditModel>.From(thumbnailResult);
        }

        course.Title = input.Title.Trim();
        course.InstructorId = instructorResult.Value!;
        course.ThumbnailPath = thumbnailResult.Value ?? course.ThumbnailPath;
        ApplyInput(course, input);

        await _dbContext.SaveChangesAsync(cancellationToken);
        InvalidateCatalogFor(course);

        return Result<CourseEditModel>.Success(ToEditModel(course), "Đã lưu khóa học.");
    }

    public async Task<Result> DeleteAsync(int courseId, bool confirmed, CancellationToken cancellationToken)
    {
        var course = await _dbContext.Courses.FirstOrDefaultAsync(existing => existing.Id == courseId, cancellationToken);
        var access = CheckAccess(course);
        if (!access.Succeeded)
        {
            return access;
        }

        if (course!.EnrollmentCount > 0 && !confirmed)
        {
            return Result.Conflict($"Khóa học có {course.EnrollmentCount} học viên, học viên sẽ không truy cập được nữa.");
        }

        _dbContext.Courses.Remove(course);
        await _dbContext.SaveChangesAsync(cancellationToken);
        InvalidateCatalogFor(course);

        return Result.Success("Đã xóa khóa học.");
    }

    public async Task<Result<CourseStatusOutcome>> ChangeStatusAsync(int courseId, CourseStatus status, CancellationToken cancellationToken)
    {
        var course = await _dbContext.Courses.FirstOrDefaultAsync(existing => existing.Id == courseId, cancellationToken);
        var access = CheckAccess(course);
        if (!access.Succeeded)
        {
            return Result<CourseStatusOutcome>.From(access);
        }

        var transition = ValidateStatusTransition(course!, status);
        if (!transition.Succeeded)
        {
            return Result<CourseStatusOutcome>.From(transition);
        }

        course!.Status = status;
        if (status == CourseStatus.Published)
        {
            course.PublishedAt ??= _timeProvider.GetUtcNow().UtcDateTime;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        InvalidateCatalogFor(course);

        var message = status == CourseStatus.Published ? "Đã xuất bản khóa học." : "Đã ẩn khóa học.";
        return Result<CourseStatusOutcome>.Success(new CourseStatusOutcome(course.Status, course.PublishedAt), message);
    }

    public async Task<IReadOnlyList<InstructorOption>> GetInstructorOptionsAsync(CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAdmin)
        {
            return Array.Empty<InstructorOption>();
        }

        return await (
                from user in _dbContext.Users
                where _dbContext.UserRoles.Any(userRole => userRole.UserId == user.Id &&
                    _dbContext.Roles.Any(role => role.Id == userRole.RoleId && InstructorRoles.Contains(role.Name!)))
                orderby user.FullName
                select new InstructorOption(user.Id, user.FullName, user.Email ?? string.Empty))
            .ToListAsync(cancellationToken);
    }

    private IQueryable<Course> FilterCourses(ManagedCourseQuery query)
    {
        var courses = _dbContext.Courses.AsNoTracking();

        if (!_currentUser.IsAdmin)
        {
            courses = courses.Where(course => course.InstructorId == _currentUser.UserId);
        }
        else if (!string.IsNullOrWhiteSpace(query.InstructorId))
        {
            courses = courses.Where(course => course.InstructorId == query.InstructorId);
        }

        if (query.Status.HasValue)
        {
            courses = courses.Where(course => course.Status == query.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim();
            courses = courses.Where(course => course.Title.Contains(keyword));
        }

        return courses;
    }

    private Result CheckAccess(Course? course)
    {
        if (course is null)
        {
            return Result.NotFound(CourseNotFoundMessage);
        }

        return _accessPolicy.CanManage(course.InstructorId) ? Result.Success() : Result.Forbidden();
    }

    private async Task<Result<string>> ResolveInstructorIdAsync(string? requestedInstructorId, string? fallbackInstructorId,
        CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAdmin || string.IsNullOrWhiteSpace(requestedInstructorId))
        {
            return fallbackInstructorId is null
                ? Result<string>.From(Result.Forbidden())
                : Result<string>.Success(fallbackInstructorId);
        }

        var instructorOptions = await GetInstructorOptionsAsync(cancellationToken);
        return instructorOptions.Any(option => option.Id == requestedInstructorId)
            ? Result<string>.Success(requestedInstructorId)
            : Result<string>.From(Result.InvalidField(nameof(CourseInput.InstructorId), "Giảng viên không hợp lệ."));
    }

    private async Task<Result> CheckCategoryExistsAsync(int categoryId, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Categories.AnyAsync(category => category.Id == categoryId, cancellationToken);
        return exists
            ? Result.Success()
            : Result.InvalidField(nameof(CourseInput.CategoryId), "Vui lòng chọn danh mục hợp lệ.");
    }

    private async Task<Result<string?>> SaveThumbnailAsync(CourseInput input, CancellationToken cancellationToken)
    {
        if (input.Thumbnail is null)
        {
            return Result<string?>.Success(null);
        }

        var saveResult = await _fileStorage.SaveImageAsync(input.Thumbnail, nameof(CourseInput.Thumbnail), cancellationToken);
        return saveResult.Succeeded
            ? Result<string?>.Success(saveResult.Value!.RelativePath)
            : Result<string?>.From(saveResult);
    }

    private static Result ValidateStatusTransition(Course course, CourseStatus requestedStatus)
    {
        return requestedStatus switch
        {
            CourseStatus.Published when course.LessonCount == 0 =>
                Result.Invalid("Cần ít nhất 1 bài giảng để xuất bản khóa học."),
            CourseStatus.Published => Result.Success(),
            CourseStatus.Hidden when course.Status == CourseStatus.Published => Result.Success(),
            CourseStatus.Hidden => Result.Invalid("Chỉ ẩn được khóa học đang xuất bản."),
            _ => Result.Invalid("Không thể chuyển khóa học về trạng thái nháp.")
        };
    }

    private static void ApplyInput(Course course, CourseInput input)
    {
        course.CategoryId = input.CategoryId;
        course.ShortDescription = input.ShortDescription.Trim();
        course.Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim();
        course.Level = input.Level;
    }

    private Task<string> GenerateUniqueSlugAsync(string title) =>
        SlugGenerator.GenerateUniqueAsync(title, SlugMaximumLength, slug =>
            _dbContext.Courses.IgnoreQueryFilters().AnyAsync(course => course.Slug == slug));

    private void InvalidateCatalogFor(Course course)
    {
        _catalogCache.InvalidateCourse(course.Id, course.Slug);
        _catalogCache.InvalidateCourseListings();
        _catalogCache.InvalidateCategories();
    }

    private static CourseEditModel ToEditModel(Course course) =>
        new(
            course.Id,
            course.Title,
            course.Slug,
            course.ShortDescription,
            course.Description,
            course.Level,
            course.Status,
            course.CategoryId,
            course.InstructorId,
            MediaUrls.ForImage(course.ThumbnailPath),
            course.LessonCount,
            course.EnrollmentCount);
}
