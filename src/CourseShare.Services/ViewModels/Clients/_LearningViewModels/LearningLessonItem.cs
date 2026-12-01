namespace CourseShare.Services.ViewModels.Clients._LearningViewModels;

public class LearningLessonItem
{
    public Guid LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public bool IsPreview { get; set; }
    public int OrderIndex { get; set; }
}
