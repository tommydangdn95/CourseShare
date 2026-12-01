namespace CourseShare.Services.Dtos.ApplicationDtos._Enrollment;

public sealed class EnrollmentItem
{
    public Guid CourseId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? ThumbnailPath { get; init; }
    public string InstructorName { get; init; } = string.Empty;
    public int LessonCount { get; init; }
    public int CompletedLessonCount { get; init; }
    public DateTime EnrolledDate { get; init; }
    public DateTime? LastAccessedDate { get; init; }
    public DateTime? CompletedDate { get; init; }
}
