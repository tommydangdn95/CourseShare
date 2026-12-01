namespace CourseShare.Services.ViewModels.Clients._LearningViewModels;

public class ProgressSummary
{
    public int CompletedLessonCount { get; set; }
    public int LessonCount { get; set; }
    public int ProgressPercent { get; set; }
    public List<Guid> CompletedLessonIds { get; set; } = new();
}
