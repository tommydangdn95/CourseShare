namespace CourseShare.Services.ViewModels.Clients._LearningViewModels;

public class LearningPage
{
    public LearningCourse Course { get; set; } = new();
    public List<LearningLessonItem> Lessons { get; set; } = new();
    public CurrentLesson CurrentLesson { get; set; } = new();
    public Guid? PreviousLessonId { get; set; }
    public Guid? NextLessonId { get; set; }
    public bool CanTrackProgress { get; set; }
    public ProgressSummary Progress { get; set; } = new();

    public bool IsCurrentLessonCompleted
    {
        get
        {
            return Progress.CompletedLessonIds.Contains(CurrentLesson.LessonId);
        }
    }

    public int CurrentLessonNumber
    {
        get
        {
            return Lessons.FindIndex(lesson => lesson.LessonId == CurrentLesson.LessonId) + 1;
        }
    }
}
