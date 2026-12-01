using CourseShare.Services.Enums;

namespace CourseShare.Services.Dtos.ApplicationDtos._Course;

public sealed class CourseDetailItem
{
    public Guid CourseId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string ShortDescription { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? ThumbnailPath { get; init; }
    public CourseLevel Level { get; init; }
    public CourseStatus Status { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public Guid InstructorId { get; init; }
    public string InstructorName { get; init; } = string.Empty;
    public string? InstructorBio { get; init; }
    public string? InstructorAvatarPath { get; init; }
    public int LessonCount { get; init; }
    public int TotalDurationSeconds { get; init; }
    public int EnrollmentCount { get; init; }
    public DateTime? PublishedDate { get; init; }
}
