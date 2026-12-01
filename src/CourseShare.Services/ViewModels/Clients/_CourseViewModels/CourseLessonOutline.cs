namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class CourseLessonOutline
{
    public Guid LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public bool IsPreview { get; set; }
}
