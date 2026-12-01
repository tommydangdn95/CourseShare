namespace CourseShare.Services.ViewModels._LessonViewModels;

public class ReorderLesson
{
    public Guid CourseId { get; set; }
    public List<Guid> LessonIds { get; set; } = new();
}
