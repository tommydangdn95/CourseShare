namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class CourseDetailPage
{
    public CourseDetail Course { get; set; } = new();
    public CourseViewerState Viewer { get; set; } = new();
}
