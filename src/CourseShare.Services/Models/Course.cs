using CourseShare.Services.Enums;

namespace CourseShare.Services.Models;

public class Course : BaseModel
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailPath { get; set; }
    public CourseLevel Level { get; set; }
    public CourseStatus Status { get; set; } = CourseStatus.Draft;
    public Guid CategoryId { get; set; }
    public Guid InstructorId { get; set; }
    public int LessonCount { get; set; }
    public int TotalDurationSeconds { get; set; }
    public int EnrollmentCount { get; set; }
    public DateTime? PublishedDate { get; set; }
}
