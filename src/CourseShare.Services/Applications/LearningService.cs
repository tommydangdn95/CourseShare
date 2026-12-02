using CourseShare.Services.Caching;
using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Enrollment;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;
using CourseShare.Services.Repositories;
using CourseShare.Services.Utils;
using CourseShare.Services.ViewModels;
using CourseShare.Services.ViewModels.Clients._LearningViewModels;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Services.Applications;

public class LearningService : ILearningService
{
    private const int FullProgressPercent = 100;
    private const double PercentMultiplier = 100.0;
    private const string CourseNotFoundMessage = "Không tìm thấy khóa học.";
    private const string LessonNotFoundMessage = "Không tìm thấy bài giảng.";
    private const string CourseListUrl = "/course";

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

    public async Task<IResultData<LearningCourseList>> GetListAsync(GetListLearning query, Guid userId)
    {
        var counts = await _enrollmentRepository.CountByStatusAsync(userId);
        var criteria = new GetListEnrollmentCriteria
        {
            UserId = userId,
            Status = query.Status
        };
        var enrollments = await _enrollmentRepository.GetListAsync(criteria);
        var emptyState = CreateEmptyState(query.Status);

        var learningCourseList = new LearningCourseList
        {
            Status = query.Status,
            LearningCount = counts.LearningCount,
            CompletedCount = counts.CompletedCount,
            Items = enrollments.Select(ToLearningCourseViewItem).ToList(),
            EmptyState = emptyState
        };
        return ResultData<LearningCourseList>.SuccessData(learningCourseList);
    }

    public async Task<IResultData<LearningCourse>> GetCourseAsync(string courseSlug, Guid userId, bool isAdmin)
    {
        var accessResult = await FindAccessibleCourseAsync(courseSlug, userId, isAdmin);
        if (!accessResult.IsSuccess)
        {
            return ResultData<LearningCourse>.From(accessResult);
        }

        var learningCourse = ToLearningCourse(accessResult.Data.Course);
        return ResultData<LearningCourse>.SuccessData(learningCourse);
    }

    public async Task<IResultData<LearningPage>> GetLessonAsync(GetLearningLesson query, Guid userId, bool isAdmin)
    {
        var accessResult = await FindAccessibleCourseAsync(query.CourseSlug, userId, isAdmin);
        if (!accessResult.IsSuccess)
        {
            return ResultData<LearningPage>.From(accessResult);
        }

        var (course, enrollment) = accessResult.Data;
        var lessons = await GetCachedLessonsAsync(course.Id);
        if (lessons.Count == 0)
        {
            return ResultData<LearningPage>.NotFound("Khóa học chưa có bài giảng.");
        }

        var targetLessonId = ChooseTargetLessonId(query.LessonId, enrollment, lessons);
        var lessonIndex = FindLessonIndex(lessons, targetLessonId);
        if (lessonIndex < 0 && query.LessonId.HasValue)
        {
            return ResultData<LearningPage>.NotFound(LessonNotFoundMessage);
        }

        lessonIndex = Math.Max(0, lessonIndex);
        var currentLessonId = lessons[lessonIndex].LessonId;
        var currentLesson = await _lessonRepository.GetByIdAsync(currentLessonId);
        if (currentLesson is null)
        {
            return ResultData<LearningPage>.NotFound(LessonNotFoundMessage);
        }

        var progress = new ProgressSummary { LessonCount = lessons.Count };
        if (enrollment is not null)
        {
            await RecordAccessAsync(enrollment, currentLesson.Id, userId);
            progress = await BuildProgressAsync(userId, course.Id, lessons);
        }

        var learningPage = new LearningPage
        {
            Course = ToLearningCourse(course),
            Lessons = lessons,
            CurrentLesson = ToCurrentLesson(currentLesson),
            PreviousLessonId = FindPreviousLessonId(lessons, lessonIndex),
            NextLessonId = FindNextLessonId(lessons, lessonIndex),
            CanTrackProgress = enrollment is not null,
            Progress = progress
        };
        return ResultData<LearningPage>.SuccessData(learningPage);
    }

    public async Task<IResultData<ProgressSummary>> CompleteAsync(UpdateLessonProgress model, Guid userId)
    {
        return await SetCompletionAsync(model.LessonId, userId, true);
    }

    public async Task<IResultData<ProgressSummary>> UncompleteAsync(UpdateLessonProgress model, Guid userId)
    {
        return await SetCompletionAsync(model.LessonId, userId, false);
    }

    private async Task<IResultData<ProgressSummary>> SetCompletionAsync(Guid lessonId, Guid userId, bool isCompleted)
    {
        var lesson = await _lessonRepository.GetByIdAsync(lessonId);
        if (lesson is null)
        {
            return ResultData<ProgressSummary>.NotFound(LessonNotFoundMessage);
        }

        var course = await _courseRepository.GetByIdAsync(lesson.CourseId);
        var enrollment = await _enrollmentRepository.GetAsync(userId, lesson.CourseId);
        if (course is null || course.Status != CourseStatus.Published || enrollment is null)
        {
            return ResultData<ProgressSummary>.Forbidden("Bạn cần đăng ký khóa học để lưu tiến độ.");
        }

        try
        {
            await SaveCompletionAsync(lesson, userId, isCompleted);
        }
        catch (DbUpdateException)
        {
            return ResultData<ProgressSummary>.Failed("Không lưu được tiến độ. Vui lòng thử lại.");
        }

        var lessons = await GetCachedLessonsAsync(lesson.CourseId);
        var progress = await BuildProgressAsync(userId, lesson.CourseId, lessons);
        await UpdateCourseCompletionAsync(enrollment, progress, userId);

        if (isCompleted)
        {
            return ResultData<ProgressSummary>.SuccessData("Đã đánh dấu hoàn thành bài học.", progress);
        }

        return ResultData<ProgressSummary>.SuccessData("Đã bỏ đánh dấu hoàn thành.", progress);
    }

    private async Task<IResultData<(Course Course, Enrollment? Enrollment)>> FindAccessibleCourseAsync(string courseSlug,
        Guid userId, bool isAdmin)
    {
        var course = await _courseRepository.GetBySlugAsync(courseSlug);
        if (course is null)
        {
            return ResultData<(Course, Enrollment?)>.NotFound(CourseNotFoundMessage);
        }

        var enrollment = await _enrollmentRepository.GetAsync(userId, course.Id);
        if (isAdmin || course.InstructorId == userId)
        {
            return ResultData<(Course, Enrollment?)>.SuccessData((course, enrollment));
        }

        if (course.Status != CourseStatus.Published)
        {
            return ResultData<(Course, Enrollment?)>.NotFound(CourseNotFoundMessage);
        }

        if (enrollment is null)
        {
            return ResultData<(Course, Enrollment?)>.Forbidden("Bạn cần đăng ký khóa học để vào học.");
        }

        return ResultData<(Course, Enrollment?)>.SuccessData((course, enrollment));
    }

    private async Task<List<LearningLessonItem>> GetCachedLessonsAsync(Guid courseId)
    {
        var cacheEntry = CacheEntry.CourseLessons(courseId);
        if (_catalogCache.TryGetValue(cacheEntry, out List<LearningLessonItem>? cachedLessons))
        {
            return cachedLessons;
        }

        var lessonItems = await _lessonRepository.GetListByCourseAsync(courseId);
        var lessons = lessonItems
            .Select(lesson => new LearningLessonItem
            {
                LessonId = lesson.LessonId,
                Title = lesson.Title,
                DurationSeconds = lesson.DurationSeconds,
                IsPreview = lesson.IsPreview,
                OrderIndex = lesson.OrderIndex
            })
            .ToList();

        _catalogCache.Set(cacheEntry, lessons);
        return lessons;
    }

    private async Task RecordAccessAsync(Enrollment enrollment, Guid lessonId, Guid userId)
    {
        enrollment.LastAccessedLessonId = lessonId;
        enrollment.LastAccessedDate = DateTime.UtcNow;
        enrollment.MarkUpdated(userId);
        await _enrollmentRepository.UpdateAsync(enrollment);
    }

    private async Task SaveCompletionAsync(Lesson lesson, Guid userId, bool isCompleted)
    {
        var progress = await _lessonProgressRepository.GetIncludingDeletedAsync(userId, lesson.Id);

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
            await _lessonProgressRepository.CreateAsync(newProgress);
            return;
        }

        if (isCompleted && progress!.IsDeleted)
        {
            progress.Restore(userId);
            progress.CompletedDate = DateTime.UtcNow;
            await _lessonProgressRepository.UpdateAsync(progress);
            return;
        }

        if (!isCompleted && progress is { IsDeleted: false })
        {
            progress.MarkDeleted(userId);
            await _lessonProgressRepository.UpdateAsync(progress);
        }
    }

    private async Task UpdateCourseCompletionAsync(Enrollment enrollment, ProgressSummary progress, Guid userId)
    {
        var isCourseCompleted = progress.LessonCount > 0 && progress.ProgressPercent == FullProgressPercent;
        DateTime? completedDate = null;
        if (isCourseCompleted)
        {
            completedDate = enrollment.CompletedDate ?? DateTime.UtcNow;
        }

        if (completedDate == enrollment.CompletedDate)
        {
            return;
        }

        enrollment.CompletedDate = completedDate;
        enrollment.MarkUpdated(userId);
        await _enrollmentRepository.UpdateAsync(enrollment);
    }

    private async Task<ProgressSummary> BuildProgressAsync(Guid userId, Guid courseId, IReadOnlyList<LearningLessonItem> lessons)
    {
        var completedLessonIds = await _lessonProgressRepository.GetCompletedLessonIdsAsync(userId, courseId);
        var currentLessonIds = lessons.Select(lesson => lesson.LessonId).ToHashSet();
        var completedCurrentLessonIds = completedLessonIds.Where(currentLessonIds.Contains).ToList();

        var progress = new ProgressSummary
        {
            CompletedLessonCount = completedCurrentLessonIds.Count,
            LessonCount = lessons.Count,
            ProgressPercent = CalculatePercent(completedCurrentLessonIds.Count, lessons.Count),
            CompletedLessonIds = completedCurrentLessonIds
        };
        return progress;
    }

    private static Guid ChooseTargetLessonId(Guid? requestedLessonId, Enrollment? enrollment,
        IReadOnlyList<LearningLessonItem> lessons)
    {
        if (requestedLessonId.HasValue)
        {
            return requestedLessonId.Value;
        }

        if (enrollment?.LastAccessedLessonId is not null)
        {
            return enrollment.LastAccessedLessonId.Value;
        }

        return lessons[0].LessonId;
    }

    private static Guid? FindPreviousLessonId(IReadOnlyList<LearningLessonItem> lessons, int lessonIndex)
    {
        if (lessonIndex <= 0)
        {
            return null;
        }

        return lessons[lessonIndex - 1].LessonId;
    }

    private static Guid? FindNextLessonId(IReadOnlyList<LearningLessonItem> lessons, int lessonIndex)
    {
        if (lessonIndex >= lessons.Count - 1)
        {
            return null;
        }

        return lessons[lessonIndex + 1].LessonId;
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

    private static int CalculatePercent(int completedLessonCount, int lessonCount)
    {
        if (lessonCount == 0)
        {
            return 0;
        }

        var percent = (int)Math.Round(completedLessonCount * PercentMultiplier / lessonCount);
        return Math.Min(FullProgressPercent, percent);
    }

    private static EmptyStateViewItem CreateEmptyState(LearningStatus status)
    {
        var message = "Bạn chưa hoàn thành khóa học nào.";
        if (status == LearningStatus.Learning)
        {
            message = "Bạn chưa đăng ký khóa học nào.";
        }

        var emptyState = new EmptyStateViewItem
        {
            Message = message,
            ActionText = "Xem danh sách khóa học",
            ActionUrl = CourseListUrl
        };
        return emptyState;
    }

    private static LearningCourseViewItem ToLearningCourseViewItem(EnrollmentItem enrollment)
    {
        var viewItem = new LearningCourseViewItem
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
        };
        return viewItem;
    }

    private static CurrentLesson ToCurrentLesson(Lesson lesson)
    {
        var currentLesson = new CurrentLesson
        {
            LessonId = lesson.Id,
            Title = lesson.Title,
            Content = lesson.Content,
            VideoUrl = MediaUrls.ForLessonVideo(lesson.Id),
            VideoContentType = lesson.VideoContentType,
            DurationSeconds = lesson.DurationSeconds
        };
        return currentLesson;
    }

    private static LearningCourse ToLearningCourse(Course course)
    {
        var learningCourse = new LearningCourse
        {
            CourseId = course.Id,
            Title = course.Title,
            Slug = course.Slug
        };
        return learningCourse;
    }
}
