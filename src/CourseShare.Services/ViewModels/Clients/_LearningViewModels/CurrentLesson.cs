namespace CourseShare.Services.ViewModels.Clients._LearningViewModels;

public class CurrentLesson
{
    public Guid LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string VideoUrl { get; set; } = string.Empty;
    public string VideoContentType { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
}
