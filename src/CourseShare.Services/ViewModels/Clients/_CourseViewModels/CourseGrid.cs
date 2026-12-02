namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class CourseGrid
{
    public List<CourseCardViewItem> Courses { get; set; } = new();
    public EmptyStateViewItem EmptyState { get; set; } = new();
}
