using CourseShare.Services.Enums;
using CourseShare.Services.Utils;

namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class CourseDetail
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public CourseLevel Level { get; set; }
    public CourseStatus Status { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public Guid InstructorId { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public string? InstructorBio { get; set; }
    public string? InstructorAvatarUrl { get; set; }
    public int LessonCount { get; set; }
    public int TotalDurationSeconds { get; set; }
    public int EnrollmentCount { get; set; }
    public DateTime? PublishedDate { get; set; }
    public List<CourseLessonOutline> Lessons { get; set; } = new();

    public string LevelLabel
    {
        get
        {
            return EnumHelper.GetDisplayName(Level);
        }
    }

    public string StatusLabel
    {
        get
        {
            return EnumHelper.GetDisplayName(Status);
        }
    }
}
