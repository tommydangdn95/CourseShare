using CourseShare.Services.Enums;
using CourseShare.Services.Utils;

namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class CourseCardViewItem
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public CourseLevel Level { get; set; }
    public int LessonCount { get; set; }
    public int TotalDurationSeconds { get; set; }
    public int EnrollmentCount { get; set; }

    public string LevelLabel
    {
        get
        {
            return EnumHelper.GetDisplayName(Level);
        }
    }
}
