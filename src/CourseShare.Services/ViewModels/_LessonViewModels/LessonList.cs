using CourseShare.Services.Enums;
using CourseShare.Services.Utils;

namespace CourseShare.Services.ViewModels._LessonViewModels;

public class LessonList
{
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string CourseSlug { get; set; } = string.Empty;
    public CourseStatus CourseStatus { get; set; }
    public List<LessonViewItem> Items { get; set; } = new();
    public string ManagementBasePath { get; set; } = string.Empty;

    public string CourseStatusLabel => EnumHelper.GetDisplayName(CourseStatus);
    public int TotalDurationSeconds => Items.Sum(lesson => lesson.DurationSeconds);
}
