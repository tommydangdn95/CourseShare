using CourseShare.Domain.Data;
using CourseShare.Domain.Entities;
using CourseShare.Domain.Enums;
using CourseShare.Service.Access;
using CourseShare.Service.Caching;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Lessons;
using CourseShare.Service.Interfaces;
using CourseShare.Service.Storage;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Service.Implementations;

public sealed class LessonManagementService : ILessonManagementService
{
    private const int MaximumDurationSeconds = 86_400;
    private const string CourseNotFoundMessage = "Không tìm thấy khóa học.";
    private const string LessonNotFoundMessage = "Không tìm thấy bài giảng.";

    private readonly AppDbContext _dbContext;
    private readonly CourseAccessPolicy _accessPolicy;
    private readonly IFileStorageService _fileStorage;
    private readonly ICatalogCache _catalogCache;
    private readonly TimeProvider _timeProvider;

    public LessonManagementService(AppDbContext dbContext, CourseAccessPolicy accessPolicy,
        IFileStorageService fileStorage, ICatalogCache catalogCache, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _accessPolicy = accessPolicy;
        _fileStorage = fileStorage;
        _catalogCache = catalogCache;
        _timeProvider = timeProvider;
    }

    public async Task<Result<ManagedLessonList>> GetLessonsAsync(int courseId, CancellationToken cancellationToken)
    {
        var course = await _dbContext.Courses.AsNoTracking()
            .FirstOrDefaultAsync(existing => existing.Id == courseId, cancellationToken);
        var access = CheckCourseAccess(course);
        if (!access.Succeeded)
        {
            return Result<ManagedLessonList>.From(access);
        }

        var lessons = await _dbContext.Lessons.AsNoTracking()
            .Where(lesson => lesson.CourseId == courseId)
            .OrderBy(lesson => lesson.OrderIndex)
            .Select(lesson => new ManagedLessonItem(
                lesson.Id, lesson.Title, lesson.DurationSeconds, lesson.FileSizeBytes, lesson.IsPreview, lesson.OrderIndex))
            .ToListAsync(cancellationToken);

        return Result<ManagedLessonList>.Success(new ManagedLessonList(ToCourseSummary(course!), lessons));
    }

    public async Task<Result<LessonEditModel>> GetLessonAsync(int lessonId, CancellationToken cancellationToken)
    {
        var lesson = await _dbContext.Lessons.AsNoTracking()
            .FirstOrDefaultAsync(existing => existing.Id == lessonId, cancellationToken);
        if (lesson is null)
        {
            return Result<LessonEditModel>.From(Result.NotFound(LessonNotFoundMessage));
        }

        var course = await _dbContext.Courses.AsNoTracking()
            .FirstOrDefaultAsync(existing => existing.Id == lesson.CourseId, cancellationToken);
        var access = CheckCourseAccess(course);

        return access.Succeeded
            ? Result<LessonEditModel>.Success(ToEditModel(lesson, course!))
            : Result<LessonEditModel>.From(access);
    }

    public async Task<Result<LessonEditModel>> CreateAsync(int courseId, LessonInput input, CancellationToken cancellationToken)
    {
        var course = await _dbContext.Courses.FirstOrDefaultAsync(existing => existing.Id == courseId, cancellationToken);
        var access = CheckCourseAccess(course);
        if (!access.Succeeded)
        {
            return Result<LessonEditModel>.From(access);
        }

        if (input.Video is null)
        {
            return Result<LessonEditModel>.From(Result.InvalidField(nameof(LessonInput.Video), "Vui lòng chọn file video."));
        }

        var videoResult = await _fileStorage.SaveVideoAsync(input.Video, nameof(LessonInput.Video), cancellationToken);
        if (!videoResult.Succeeded)
        {
            return Result<LessonEditModel>.From(videoResult);
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var highestOrderIndex = await _dbContext.Lessons
            .Where(lesson => lesson.CourseId == courseId)
            .MaxAsync(lesson => (int?)lesson.OrderIndex, cancellationToken) ?? 0;

        var newLesson = new Lesson { CourseId = courseId, OrderIndex = highestOrderIndex + 1 };
        ApplyInput(newLesson, input);
        ApplyVideo(newLesson, videoResult.Value!, input.DurationSeconds);
        _dbContext.Lessons.Add(newLesson);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await RecalculateCourseTotalsAsync(course!, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        InvalidateCatalogFor(course!);

        return Result<LessonEditModel>.Success(ToEditModel(newLesson, course!), "Đã thêm bài giảng.");
    }

    public async Task<Result<LessonEditModel>> UpdateAsync(int lessonId, LessonInput input, CancellationToken cancellationToken)
    {
        var lesson = await _dbContext.Lessons.FirstOrDefaultAsync(existing => existing.Id == lessonId, cancellationToken);
        if (lesson is null)
        {
            return Result<LessonEditModel>.From(Result.NotFound(LessonNotFoundMessage));
        }

        var course = await _dbContext.Courses.FirstOrDefaultAsync(existing => existing.Id == lesson.CourseId, cancellationToken);
        var access = CheckCourseAccess(course);
        if (!access.Succeeded)
        {
            return Result<LessonEditModel>.From(access);
        }

        if (input.Video is not null)
        {
            var videoResult = await _fileStorage.SaveVideoAsync(input.Video, nameof(LessonInput.Video), cancellationToken);
            if (!videoResult.Succeeded)
            {
                return Result<LessonEditModel>.From(videoResult);
            }

            ApplyVideo(lesson, videoResult.Value!, input.DurationSeconds);
        }

        ApplyInput(lesson, input);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await RecalculateCourseTotalsAsync(course!, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        InvalidateCatalogFor(course!);

        return Result<LessonEditModel>.Success(ToEditModel(lesson, course!), "Đã lưu bài giảng.");
    }

    public async Task<Result<LessonDeletionOutcome>> DeleteAsync(int lessonId, CancellationToken cancellationToken)
    {
        var lesson = await _dbContext.Lessons.FirstOrDefaultAsync(existing => existing.Id == lessonId, cancellationToken);
        if (lesson is null)
        {
            return Result<LessonDeletionOutcome>.From(Result.NotFound(LessonNotFoundMessage));
        }

        var course = await _dbContext.Courses.FirstOrDefaultAsync(existing => existing.Id == lesson.CourseId, cancellationToken);
        var access = CheckCourseAccess(course);
        if (!access.Succeeded)
        {
            return Result<LessonDeletionOutcome>.From(access);
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        await _dbContext.LessonProgresses
            .Where(progress => progress.LessonId == lessonId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(progress => progress.IsDeleted, true)
                .SetProperty(progress => progress.DeletedAt, now)
                .SetProperty(progress => progress.UpdatedAt, now), cancellationToken);

        await _dbContext.Enrollments
            .Where(enrollment => enrollment.LastAccessedLessonId == lessonId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(enrollment => enrollment.LastAccessedLessonId, (int?)null)
                .SetProperty(enrollment => enrollment.UpdatedAt, now), cancellationToken);

        _dbContext.Lessons.Remove(lesson);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await RecalculateCourseTotalsAsync(course!, cancellationToken);

        var courseWasHidden = await HideCourseWithoutLessonsAsync(course!, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        InvalidateCatalogFor(course!);

        var message = courseWasHidden
            ? "Đã xóa bài giảng. Khóa học không còn bài nào nên đã được chuyển sang trạng thái ẩn."
            : "Đã xóa bài giảng.";
        return Result<LessonDeletionOutcome>.Success(new LessonDeletionOutcome(courseWasHidden), message);
    }

    public async Task<Result> ReorderAsync(int courseId, IReadOnlyList<int> orderedLessonIds, CancellationToken cancellationToken)
    {
        var course = await _dbContext.Courses.AsNoTracking()
            .FirstOrDefaultAsync(existing => existing.Id == courseId, cancellationToken);
        var access = CheckCourseAccess(course);
        if (!access.Succeeded)
        {
            return access;
        }

        var lessons = await _dbContext.Lessons
            .Where(lesson => lesson.CourseId == courseId)
            .ToListAsync(cancellationToken);

        var containsExactlyCourseLessons = orderedLessonIds.Count == lessons.Count &&
            orderedLessonIds.Distinct().Count() == lessons.Count &&
            lessons.All(lesson => orderedLessonIds.Contains(lesson.Id));
        if (!containsExactlyCourseLessons)
        {
            return Result.Invalid("Danh sách bài giảng không khớp với khóa học. Vui lòng tải lại trang.");
        }

        var lessonsById = lessons.ToDictionary(lesson => lesson.Id);
        for (var position = 0; position < orderedLessonIds.Count; position++)
        {
            lessonsById[orderedLessonIds[position]].OrderIndex = position + 1;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        InvalidateCatalogFor(course!);

        return Result.Success("Đã lưu thứ tự bài giảng.");
    }

    private Result CheckCourseAccess(Course? course)
    {
        if (course is null)
        {
            return Result.NotFound(CourseNotFoundMessage);
        }

        return _accessPolicy.CanManage(course.InstructorId) ? Result.Success() : Result.Forbidden();
    }

    private async Task RecalculateCourseTotalsAsync(Course course, CancellationToken cancellationToken)
    {
        var totals = await _dbContext.Lessons
            .Where(lesson => lesson.CourseId == course.Id)
            .GroupBy(lesson => lesson.CourseId)
            .Select(group => new { Count = group.Count(), Duration = group.Sum(lesson => lesson.DurationSeconds) })
            .FirstOrDefaultAsync(cancellationToken);

        course.LessonCount = totals?.Count ?? 0;
        course.TotalDurationSeconds = totals?.Duration ?? 0;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<bool> HideCourseWithoutLessonsAsync(Course course, CancellationToken cancellationToken)
    {
        if (course.Status != CourseStatus.Published || course.LessonCount > 0)
        {
            return false;
        }

        course.Status = CourseStatus.Hidden;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private void InvalidateCatalogFor(Course course)
    {
        _catalogCache.InvalidateCourse(course.Id, course.Slug);
        _catalogCache.InvalidateCourseListings();
        _catalogCache.InvalidateCategories();
    }

    private static void ApplyInput(Lesson lesson, LessonInput input)
    {
        lesson.Title = input.Title.Trim();
        lesson.Content = string.IsNullOrWhiteSpace(input.Content) ? null : input.Content.Trim();
        lesson.IsPreview = input.IsPreview;
    }

    private static void ApplyVideo(Lesson lesson, StoredFile video, int durationSeconds)
    {
        lesson.VideoPath = video.RelativePath;
        lesson.VideoContentType = video.ContentType;
        lesson.OriginalFileName = video.OriginalFileName;
        lesson.FileSizeBytes = video.SizeInBytes;
        lesson.DurationSeconds = Math.Clamp(durationSeconds, 0, MaximumDurationSeconds);
    }

    private static LessonCourseSummary ToCourseSummary(Course course) =>
        new(course.Id, course.Title, course.Slug, course.Status);

    private static LessonEditModel ToEditModel(Lesson lesson, Course course) =>
        new(
            lesson.Id,
            ToCourseSummary(course),
            lesson.Title,
            lesson.Content,
            lesson.IsPreview,
            lesson.DurationSeconds,
            lesson.OriginalFileName,
            lesson.FileSizeBytes,
            MediaUrls.ForLessonVideo(lesson.Id));
}
