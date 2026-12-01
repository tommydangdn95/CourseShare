namespace CourseShare.Services.ViewModels.Clients._LearningViewModels;

public class GetLearningLesson
{
    public string CourseSlug { get; set; } = string.Empty;
    public Guid? LessonId { get; set; }
}
