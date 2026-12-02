using CourseShare.Services.Enums;
using CourseShare.Services.Utils;

namespace CourseShare.Services.ViewModels._CourseViewModels;

public class CourseViewItem
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public CourseStatus Status { get; set; }
    public int LessonCount { get; set; }
    public int EnrollmentCount { get; set; }
    public DateTime LastModifiedDate { get; set; }

    public string StatusLabel
    {
        get
        {
            return EnumHelper.GetDisplayName(Status);
        }
    }

    public bool CanHide
    {
        get
        {
            return Status == CourseStatus.Published;
        }
    }
}
