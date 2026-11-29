using CourseShare.Domain.Data;
using CourseShare.Domain.Entities;
using CourseShare.Domain.Enums;
using CourseShare.Service.Access;
using CourseShare.Service.Caching;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Learning;
using CourseShare.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Service.Implementations;

public sealed class LearningService : ILearningService
{
    private const int FullProgressPercent = 100;
    private const string CourseNotFoundMessage = "Không tìm thấy khóa học.";
    private const string LessonNotFoundMessage = "Không tìm thấy bài giảng.";

    private readonly AppDbContext _dbContext;
    private readonly ICurrentUser _currentUser;
    private readonly CourseAccessPolicy _accessPolicy;
    private readonly ICatalogCache _catalogCache;
    private readonly TimeProvider _timeProvider;

    public LearningService(AppDbContext dbContext, ICurrentUser currentUser, CourseAccessPolicy accessPolicy,
        ICatalogCache catalogCache, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _accessPolicy = accessPolicy;
        _catalogCache = catalogCache;
        _timeProvider = timeProvider;
    }

    public async Task<Result<LearningCourse>> GetAccessibleCourseAsync(string courseSlug, CancellationToken cancellationToken)
    {
        var course = await _dbContext.Courses.AsNoTracking()
            .FirstOrDefaultAsync(existing => existing.Slug == courseSlug, cancellationToken);
        if (course is null)
        {
            return Result<LearningCourse>.From(Result.NotFound(CourseNotFoundMessage));
        }

        var enrollment = await FindEnrollmentAsync(course.Id, cancellationToken);
        var access = CheckLearningAccess(course, enrollment);

        return access.Succeeded
            ? Result<LearningCourse>.Success(new LearningCourse(course.Id, course.Title, course.Slug))
            : Result<LearningCourse>.From(access);
    }

    public async Task<Result<LearningPage>> GetLearningPageAsync(string courseSlug, int? lessonId,
        CancellationToken cancellationToken)
    {
        var course = await _dbContext.Courses.AsNoTracking()
            .FirstOrDefaultAsync(existing => existing.Slug == courseSlug, cancellationToken);
        if (course is null)
        {
            return Result<LearningPage>.From(Result.NotFound(CourseNotFoundMessage));
        }

        var enrollment = await FindEnrollmentAsync(course.Id, cancellationToken);
        var access = CheckLearningAccess(course, enrollment);
        if (!access.Succeeded)
        {
            return Result<LearningPage>.From(access);
        }

        var lessons = await GetCachedLessonsAsync(course.Id, cancellationToken);
        if (lessons.Count == 0)
        {
            return Result<LearningPage>.From(Result.NotFound("Khóa học chưa có bài giảng."));
        }

        var targetLessonId = lessonId ?? enrollment?.LastAccessedLessonId ?? lessons[0].Id;
        var lessonIndex = FindLessonIndex(lessons, targetLessonId);
        if (lessonIndex < 0)
        {
            if (lessonId.HasValue)
            {
                return Result<LearningPage>.From(Result.NotFound(LessonNotFoundMessage));
            }

            lessonIndex = 0;
        }

        var currentLesson = await LoadCurrentLessonAsync(lessons[lessonIndex].Id, cancellationToken);
        if (enrollment is not null)
        {
            enrollment.RecordAccess(currentLesson.Id, _timeProvider.GetUtcNow().UtcDateTime);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var progress = enrollment is null
            ? EmptyProgress(lessons.Count)
            : await BuildProgressAsync(enrollment.UserId, course.Id, lessons, cancellationToken);

        return Result<LearningPage>.Success(new LearningPage(
            new LearningCourse(course.Id, course.Title, course.Slug),
            lessons,
            currentLesson,
            lessonIndex > 0 ? lessons[lessonIndex - 1].Id : null,
            lessonIndex < lessons.Count - 1 ? lessons[lessonIndex + 1].Id : null,
            enrollment is not null,
            progress));
    }

    public async Task<Result<ProgressSummary>> SetLessonCompletionAsync(int lessonId, bool isCompleted,
        CancellationToken cancellationToken)
    {
        var lesson = await _dbContext.Lessons.AsNoTracking()
            .FirstOrDefaultAsync(existing => existing.Id == lessonId, cancellationToken);
        if (lesson is null)
        {
            return Result<ProgressSummary>.From(Result.NotFound(LessonNotFoundMessage));
        }

        var courseIsPublished = await _dbContext.Courses
            .AnyAsync(course => course.Id == lesson.CourseId && course.Status == CourseStatus.Published, cancellationToken);
        var enrollment = await FindEnrollmentAsync(lesson.CourseId, cancellationToken);
        if (!courseIsPublished || enrollment is null)
        {
            return Result<ProgressSummary>.From(Result.Forbidden("Bạn cần đăng ký khóa học để lưu tiến độ."));
        }

        try
        {
            await SaveCompletionAsync(enrollment.UserId, lesson, isCompleted, cancellationToken);
        }
        catch (DbUpdateException)
        {
            _dbContext.ChangeTracker.Clear();
        }

        var lessons = await GetCachedLessonsAsync(lesson.CourseId, cancellationToken);
        var progress = await BuildProgressAsync(enrollment.UserId, lesson.CourseId, lessons, cancellationToken);
        await UpdateCourseCompletionAsync(enrollment.Id, progress, cancellationToken);

        var message = isCompleted ? "Đã đánh dấu hoàn thành bài học." : "Đã bỏ đánh dấu hoàn thành.";
        return Result<ProgressSummary>.Success(progress, message);
    }

    private async Task<Enrollment?> FindEnrollmentAsync(int courseId, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return null;
        }

        return await _dbContext.Enrollments
            .FirstOrDefaultAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId, cancellationToken);
    }

    private Result CheckLearningAccess(Course course, Enrollment? enrollment)
    {
        if (_accessPolicy.CanManage(course.InstructorId))
        {
            return Result.Success();
        }

        if (course.Status != CourseStatus.Published)
        {
            return Result.NotFound(CourseNotFoundMessage);
        }

        return enrollment is null
            ? Result.Forbidden("Bạn cần đăng ký khóa học để vào học.")
            : Result.Success();
    }

    private Task<IReadOnlyList<LearningLessonItem>> GetCachedLessonsAsync(int courseId, CancellationToken cancellationToken) =>
        _catalogCache.GetOrCreateAsync(CacheEntry.CourseLessons(courseId), async () =>
            (IReadOnlyList<LearningLessonItem>)await _dbContext.Lessons.AsNoTracking()
                .Where(lesson => lesson.CourseId == courseId)
                .OrderBy(lesson => lesson.OrderIndex)
                .Select(lesson => new LearningLessonItem(
                    lesson.Id, lesson.Title, lesson.DurationSeconds, lesson.IsPreview, lesson.OrderIndex))
                .ToListAsync(cancellationToken));

    private async Task<CurrentLesson> LoadCurrentLessonAsync(int lessonId, CancellationToken cancellationToken)
    {
        var lesson = await _dbContext.Lessons.AsNoTracking()
            .Where(candidate => candidate.Id == lessonId)
            .Select(candidate => new { candidate.Id, candidate.Title, candidate.Content, candidate.DurationSeconds })
            .FirstAsync(cancellationToken);

        return new CurrentLesson(lesson.Id, lesson.Title, lesson.Content, MediaUrls.ForLessonVideo(lesson.Id), lesson.DurationSeconds);
    }

    private async Task SaveCompletionAsync(string userId, Lesson lesson, bool isCompleted, CancellationToken cancellationToken)
    {
        var progress = await _dbContext.LessonProgresses.IgnoreQueryFilters()
            .FirstOrDefaultAsync(existing => existing.UserId == userId && existing.LessonId == lesson.Id, cancellationToken);
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        if (isCompleted && progress is null)
        {
            _dbContext.LessonProgresses.Add(new LessonProgress
            {
                UserId = userId,
                CourseId = lesson.CourseId,
                LessonId = lesson.Id,
                CompletedAt = now
            });
        }
        else if (isCompleted && progress!.IsDeleted)
        {
            progress.MarkCompletedAgain(now);
        }
        else if (!isCompleted && progress is { IsDeleted: false })
        {
            _dbContext.LessonProgresses.Remove(progress);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task UpdateCourseCompletionAsync(int enrollmentId, ProgressSummary progress, CancellationToken cancellationToken)
    {
        var enrollment = await _dbContext.Enrollments.FirstAsync(existing => existing.Id == enrollmentId, cancellationToken);
        var isCourseCompleted = progress.LessonCount > 0 && progress.ProgressPercent == FullProgressPercent;

        enrollment.CompletedAt = isCourseCompleted
            ? enrollment.CompletedAt ?? _timeProvider.GetUtcNow().UtcDateTime
            : null;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<ProgressSummary> BuildProgressAsync(string userId, int courseId,
        IReadOnlyList<LearningLessonItem> lessons, CancellationToken cancellationToken)
    {
        var completedLessonIds = await _dbContext.LessonProgresses.AsNoTracking()
            .Where(progress => progress.UserId == userId && progress.CourseId == courseId)
            .Select(progress => progress.LessonId)
            .ToListAsync(cancellationToken);

        var currentLessonIds = lessons.Select(lesson => lesson.Id).ToHashSet();
        var completedCurrentLessonIds = completedLessonIds.Where(currentLessonIds.Contains).ToList();
        var percent = lessons.Count == 0
            ? 0
            : (int)Math.Round(completedCurrentLessonIds.Count * 100.0 / lessons.Count);

        return new ProgressSummary(completedCurrentLessonIds.Count, lessons.Count, percent, completedCurrentLessonIds);
    }

    private static ProgressSummary EmptyProgress(int lessonCount) =>
        new(0, lessonCount, 0, Array.Empty<int>());

    private static int FindLessonIndex(IReadOnlyList<LearningLessonItem> lessons, int lessonId)
    {
        for (var index = 0; index < lessons.Count; index++)
        {
            if (lessons[index].Id == lessonId)
            {
                return index;
            }
        }

        return -1;
    }
}
