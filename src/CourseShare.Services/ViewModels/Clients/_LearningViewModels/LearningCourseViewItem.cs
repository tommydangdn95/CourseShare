namespace CourseShare.Services.ViewModels.Clients._LearningViewModels;

public class LearningCourseViewItem
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public int CompletedLessonCount { get; set; }
    public int LessonCount { get; set; }
    public int ProgressPercent { get; set; }
    public DateTime EnrolledDate { get; set; }
    public DateTime? CompletedDate { get; set; }
}
