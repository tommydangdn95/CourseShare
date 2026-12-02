using CourseShare.Services.Enums;

namespace CourseShare.Services.ViewModels.Clients._LearningViewModels;

public class LearningCourseList
{
    public LearningStatus Status { get; set; }
    public int LearningCount { get; set; }
    public int CompletedCount { get; set; }
    public List<LearningCourseViewItem> Items { get; set; } = new();
    public EmptyStateViewItem EmptyState { get; set; } = new();

    public bool IsLearningSelected
    {
        get
        {
            return Status == LearningStatus.Learning;
        }
    }
}
