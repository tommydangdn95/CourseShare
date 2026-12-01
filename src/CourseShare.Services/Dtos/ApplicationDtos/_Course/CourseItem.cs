using CourseShare.Services.Enums;

namespace CourseShare.Services.Dtos.ApplicationDtos._Course;

public sealed class CourseItem
{
    public Guid CourseId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string ShortDescription { get; init; } = string.Empty;
    public string? ThumbnailPath { get; init; }
    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public Guid InstructorId { get; init; }
    public string InstructorName { get; init; } = string.Empty;
    public CourseLevel Level { get; init; }
    public CourseStatus Status { get; init; }
    public int LessonCount { get; init; }
    public int TotalDurationSeconds { get; init; }
    public int EnrollmentCount { get; init; }
    public DateTime? PublishedDate { get; init; }
    public DateTime LastModifiedDate { get; init; }
}
