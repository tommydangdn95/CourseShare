namespace CourseShare.Services.ViewModels._LessonViewModels;

public class LessonViewItem
{
    public Guid LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public long FileSizeBytes { get; set; }
    public bool IsPreview { get; set; }
    public int OrderIndex { get; set; }
}
