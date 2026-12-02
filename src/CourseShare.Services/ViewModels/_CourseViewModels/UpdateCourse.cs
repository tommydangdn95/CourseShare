using CourseShare.Services.Enums;
using CourseShare.Services.Utils;

namespace CourseShare.Services.ViewModels._CourseViewModels;

public class UpdateCourse : CreateCourse
{
    public Guid CourseId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public CourseStatus Status { get; set; }
    public string? ThumbnailUrl { get; set; }
    public int LessonCount { get; set; }
    public int EnrollmentCount { get; set; }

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
