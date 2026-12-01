using CourseShare.Services.Caching;
using CourseShare.Services.Dtos;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;
using CourseShare.Services.Repositories;
using CourseShare.Services.Utils;
using CourseShare.Services.ViewModels.Clients._LearningViewModels;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Services.Applications;

public class LearningService : ILearningService
{
    private const int FullProgressPercent = 100;
    private const string CourseNotFoundMessage = "Không tìm thấy khóa học.";
    private const string LessonNotFoundMessage = "Không tìm thấy bài giảng.";

    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ILessonProgressRepository _lessonProgressRepository;
    private readonly ILessonRepository _lessonRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ICatalogCache _catalogCache;

    public LearningService(IEnrollmentRepository enrollmentRepository, ILessonProgressRepository lessonProgressRepository,
        ILessonRepository lessonRepository, ICourseRepository courseRepository, ICatalogCache catalogCache)
    {
        _enrollmentRepository = enrollmentRepository;
        _lessonProgressRepository = lessonProgressRepository;
        _lessonRepository = lessonRepository;
        _courseRepository = courseRepository;
        _catalogCache = catalogCache;
    }

    public async Task<IResultData<LearningCourseList>> GetListAsync(GetListLearning query, Guid userId,
        CancellationToken cancellationToken)
    {
        var counts = await _enrollmentRepository.CountByStatusAsync(userId, cancellationToken);
        var enrollments = await _enrollmentRepository.GetListAsync(
            new GetListEnrollmentCriteria { UserId = userId, Status = query.Status }, cancellationToken);

        return ResultData<LearningCourseList>.SuccessData(new LearningCourseList
        {
            Status = query.Status,
            LearningCount = counts.LearningCount,
            CompletedCount = counts.CompletedCount,
            Items = enrollments.Select(enrollment => new LearningCourseViewItem
            {
                CourseId = enrollment.CourseId,
                Title = enrollment.Title,
                Slug = enrollment.Slug,
                ThumbnailUrl = MediaUrls.ForThumbnail(enrollment.CourseId, enrollment.ThumbnailPath),
                InstructorName = enrollment.InstructorName,
                CompletedLessonCount = enrollment.CompletedLessonCount,
                LessonCount = enrollment.LessonCount,
                ProgressPercent = CalculatePercent(enrollment.CompletedLessonCount, enrollment.LessonCount),
                EnrolledDate = enrollment.EnrolledDate,
                CompletedDate = enrollment.CompletedDate
            }).ToList()
        });
    }

    public async Task<IResultData<LearningCourse>> GetCourseAsync(string courseSlug, Guid userId, bool isAdmin,
        CancellationToken cancellationToken)
    {
        var accessResult = await FindAccessibleCourseAsync(courseSlug, userId, isAdmin, cancellationToken);
        if (!accessResult.IsSuccess)
        {
            return ResultData<LearningCourse>.From(accessResult);
        }

        return ResultData<LearningCourse>.SuccessData(ToLearningCourse(accessResult.Data.Course));
    }

    public async Task<IResultData<LearningPage>> GetLessonAsync(GetLearningLesson query, Guid userId, bool isAdmin,
        CancellationToken cancellationToken)
    {
        var accessResult = await FindAccessibleCourseAsync(query.CourseSlug, userId, isAdmin, cancellationToken);
        if (!accessResult.IsSuccess)
        {
            return ResultData<LearningPage>.From(accessResult);
        }

        var (course, enrollment) = accessResult.Data;
        var lessons = await GetCachedLessonsAsync(course.Id, cancellationToken);
        if (lessons.Count == 0)
        {
            return ResultData<LearningPage>.From(Result.NotFound("Khóa học chưa có bài giảng."));
        }

        var lessonIndex = FindLessonIndex(lessons, query.LessonId ?? enrollment?.LastAccessedLessonId ?? lessons[0].LessonId);
        if (lessonIndex < 0 && query.LessonId.HasValue)
        {
            return ResultData<LearningPage>.From(Result.NotFound(LessonNotFoundMessage));
        }

        lessonIndex = Math.Max(0, lessonIndex);
        var currentLesson = await _lessonRepository.GetByIdAsync(lessons[lessonIndex].LessonId, cancellationToken);
        if (currentLesson is null)
        {
            return ResultData<LearningPage>.From(Result.NotFound(LessonNotFoundMessage));
        }

        if (enrollment is not null)
        {
            await RecordAccessAsync(enrollment, currentLesson.Id, userId, cancellationToken);
        }

        var progress = enrollment is null
            ? new ProgressSummary { LessonCount = lessons.Count }
            : await BuildProgressAsync(userId, course.Id, lessons, cancellationToken);

        return ResultData<LearningPage>.SuccessData(new LearningPage
        {
            Course = ToLearningCourse(course),
            Lessons = lessons,
            CurrentLesson = new CurrentLesson
            {
                LessonId = currentLesson.Id,
                Title = currentLesson.Title,
                Content = currentLesson.Content,
                VideoUrl = MediaUrls.ForLessonVideo(currentLesson.Id),
                VideoContentType = currentLesson.VideoContentType,
                DurationSeconds = currentLesson.DurationSeconds
            },
            PreviousLessonId = lessonIndex > 0 ? lessons[lessonIndex - 1].LessonId : null,
            NextLessonId = lessonIndex < lessons.Count - 1 ? lessons[lessonIndex + 1].LessonId : null,
            CanTrackProgress = enrollment is not null,
            Progress = progress
        });
    }

    public Task<IResultData<ProgressSummary>> CompleteAsync(UpdateLessonProgress model, Guid userId,
        CancellationToken cancellationToken) =>
        SetCompletionAsync(model.LessonId, userId, isCompleted: true, cancellationToken);

    public Task<IResultData<ProgressSummary>> UncompleteAsync(UpdateLessonProgress model, Guid userId,
        CancellationToken cancellationToken) =>
        SetCompletionAsync(model.LessonId, userId, isCompleted: false, cancellationToken);

    private async Task<IResultData<ProgressSummary>> SetCompletionAsync(Guid lessonId, Guid userId, bool isCompleted,
        CancellationToken cancellationToken)
    {
        var lesson = await _lessonRepository.GetByIdAsync(lessonId, cancellationToken);
        if (lesson is null)
        {
            return ResultData<ProgressSummary>.From(Result.NotFound(LessonNotFoundMessage));
        }

        var course = await _courseRepository.GetByIdAsync(lesson.CourseId, cancellationToken);
        var enrollment = await _enrollmentRepository.GetAsync(userId, lesson.CourseId, cancellationToken);
        if (course is null || course.Status != CourseStatus.Published || enrollment is null)
        {
            return ResultData<ProgressSummary>.From(Result.Forbidden("Bạn cần đăng ký khóa học để lưu tiến độ."));
        }

        try
        {
            await SaveCompletionAsync(lesson, userId, isCompleted, cancellationToken);
        }
        catch (DbUpdateException)
        {
            return ResultData<ProgressSummary>.From(Result.Failed("Không lưu được tiến độ. Vui lòng thử lại."));
        }

        var lessons = await GetCachedLessonsAsync(lesson.CourseId, cancellationToken);
        var progress = await BuildProgressAsync(userId, lesson.CourseId, lessons, cancellationToken);
        await UpdateCourseCompletionAsync(enrollment, progress, userId, cancellationToken);

        return ResultData<ProgressSummary>.SuccessData(
            isCompleted ? "Đã đánh dấu hoàn thành bài học." : "Đã bỏ đánh dấu hoàn thành.", progress);
    }

    private async Task<IResultData<(Course Course, Enrollment? Enrollment)>> FindAccessibleCourseAsync(string courseSlug,
        Guid userId, bool isAdmin, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetBySlugAsync(courseSlug, cancellationToken);
        if (course is null)
        {
            return ResultData<(Course, Enrollment?)>.From(Result.NotFound(CourseNotFoundMessage));
        }

        var enrollment = await _enrollmentRepository.GetAsync(userId, course.Id, cancellationToken);
        if (isAdmin || course.InstructorId == userId)
        {
            return ResultData<(Course, Enrollment?)>.SuccessData((course, enrollment));
        }

        if (course.Status != CourseStatus.Published)
        {
            return ResultData<(Course, Enrollment?)>.From(Result.NotFound(CourseNotFoundMessage));
        }

        return enrollment is null
            ? ResultData<(Course, Enrollment?)>.From(Result.Forbidden("Bạn cần đăng ký khóa học để vào học."))
            : ResultData<(Course, Enrollment?)>.SuccessData((course, enrollment));
    }

    private async Task<List<LearningLessonItem>> GetCachedLessonsAsync(Guid courseId, CancellationToken cancellationToken) =>
        await _catalogCache.GetOrCreateAsync(CacheEntry.CourseLessons(courseId), async () =>
            (await _lessonRepository.GetListByCourseAsync(courseId, cancellationToken))
                .Select(lesson => new LearningLessonItem
                {
                    LessonId = lesson.LessonId,
                    Title = lesson.Title,
                    DurationSeconds = lesson.DurationSeconds,
                    IsPreview = lesson.IsPreview,
                    OrderIndex = lesson.OrderIndex
                })
                .ToList());

    private async Task RecordAccessAsync(Enrollment enrollment, Guid lessonId, Guid userId, CancellationToken cancellationToken)
    {
        enrollment.LastAccessedLessonId = lessonId;
        enrollment.LastAccessedDate = DateTime.UtcNow;
        enrollment.MarkUpdated(userId);
        await _enrollmentRepository.UpdateAsync(enrollment, cancellationToken);
    }

    private async Task SaveCompletionAsync(Lesson lesson, Guid userId, bool isCompleted, CancellationToken cancellationToken)
    {
        var progress = await _lessonProgressRepository.GetIncludingDeletedAsync(userId, lesson.Id, cancellationToken);

        if (isCompleted && progress is null)
        {
            var newProgress = new LessonProgress
            {
                UserId = userId,
                CourseId = lesson.CourseId,
                LessonId = lesson.Id,
                CompletedDate = DateTime.UtcNow
            };
            newProgress.MarkCreated(userId);
            await _lessonProgressRepository.CreateAsync(newProgress, cancellationToken);
            return;
        }

        if (isCompleted && progress!.IsDeleted)
        {
            progress.Restore(userId);
            progress.CompletedDate = DateTime.UtcNow;
            await _lessonProgressRepository.UpdateAsync(progress, cancellationToken);
            return;
        }

        if (!isCompleted && progress is { IsDeleted: false })
        {
            progress.MarkDeleted(userId);
            await _lessonProgressRepository.UpdateAsync(progress, cancellationToken);
        }
    }

    private async Task UpdateCourseCompletionAsync(Enrollment enrollment, ProgressSummary progress, Guid userId,
        CancellationToken cancellationToken)
    {
        var isCourseCompleted = progress.LessonCount > 0 && progress.ProgressPercent == FullProgressPercent;
        var completedDate = isCourseCompleted ? enrollment.CompletedDate ?? DateTime.UtcNow : (DateTime?)null;
        if (completedDate == enrollment.CompletedDate)
        {
            return;
        }

        enrollment.CompletedDate = completedDate;
        enrollment.MarkUpdated(userId);
        await _enrollmentRepository.UpdateAsync(enrollment, cancellationToken);
    }

    private async Task<ProgressSummary> BuildProgressAsync(Guid userId, Guid courseId, IReadOnlyList<LearningLessonItem> lessons,
        CancellationToken cancellationToken)
    {
        var completedLessonIds = await _lessonProgressRepository.GetCompletedLessonIdsAsync(userId, courseId, cancellationToken);
        var currentLessonIds = lessons.Select(lesson => lesson.LessonId).ToHashSet();
        var completedCurrentLessonIds = completedLessonIds.Where(currentLessonIds.Contains).ToList();

        return new ProgressSummary
        {
            CompletedLessonCount = completedCurrentLessonIds.Count,
            LessonCount = lessons.Count,
            ProgressPercent = CalculatePercent(completedCurrentLessonIds.Count, lessons.Count),
            CompletedLessonIds = completedCurrentLessonIds
        };
    }

    private static int FindLessonIndex(IReadOnlyList<LearningLessonItem> lessons, Guid lessonId)
    {
        for (var index = 0; index < lessons.Count; index++)
        {
            if (lessons[index].LessonId == lessonId)
            {
                return index;
            }
        }

        return -1;
    }

    private static int CalculatePercent(int completedLessonCount, int lessonCount) =>
        lessonCount == 0 ? 0 : Math.Min(FullProgressPercent, (int)Math.Round(completedLessonCount * 100.0 / lessonCount));

    private static LearningCourse ToLearningCourse(Course course) =>
        new() { CourseId = course.Id, Title = course.Title, Slug = course.Slug };
}
