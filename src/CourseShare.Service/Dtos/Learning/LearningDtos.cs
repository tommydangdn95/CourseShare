namespace CourseShare.Service.Dtos.Learning;

public sealed record LearningCourse(int Id, string Title, string Slug);

public sealed record LearningLessonItem(int Id, string Title, int DurationSeconds, bool IsPreview, int OrderIndex);

public sealed record CurrentLesson(int Id, string Title, string? Content, string VideoUrl, int DurationSeconds);

public sealed record ProgressSummary(
    int CompletedLessonCount,
    int LessonCount,
    int ProgressPercent,
    IReadOnlyList<int> CompletedLessonIds);

public sealed record LearningPage(
    LearningCourse Course,
    IReadOnlyList<LearningLessonItem> Lessons,
    CurrentLesson CurrentLesson,
    int? PreviousLessonId,
    int? NextLessonId,
    bool CanTrackProgress,
    ProgressSummary Progress);
