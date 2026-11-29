using CourseShare.Domain.Common;
using CourseShare.Domain.Enums;

namespace CourseShare.Domain.Entities;

public class Course : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailPath { get; set; }
    public CourseLevel Level { get; set; }
    public CourseStatus Status { get; set; } = CourseStatus.Draft;

    public int CategoryId { get; set; }

    public string InstructorId { get; set; } = string.Empty;

    public int LessonCount { get; set; }
    public int TotalDurationSeconds { get; set; }
    public int EnrollmentCount { get; set; }

    public DateTime? PublishedAt { get; set; }
}
