namespace CourseShare.Service.Dtos.Enrollments;

public enum MyLearningFilter
{
    Learning = 0,
    Completed = 1
}

public sealed record EnrollmentOutcome(int EnrollmentCount);

public sealed record MyLearningItem(
    int CourseId,
    string Title,
    string Slug,
    string? ThumbnailUrl,
    string InstructorName,
    int CompletedLessonCount,
    int LessonCount,
    int ProgressPercent,
    DateTime EnrolledAt,
    DateTime? CompletedAt);

public sealed record MyLearningCounts(int LearningCount, int CompletedCount);

public sealed record MyLearningPage(MyLearningCounts Counts, IReadOnlyList<MyLearningItem> Courses);
