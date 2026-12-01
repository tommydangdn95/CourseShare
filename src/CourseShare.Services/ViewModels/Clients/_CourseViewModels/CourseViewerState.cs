namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class CourseViewerState
{
    public bool IsAuthenticated { get; set; }
    public bool IsStudent { get; set; }
    public bool IsEnrolled { get; set; }
    public bool HasStartedLearning { get; set; }
    public bool CanManage { get; set; }
    public string ManagementBasePath { get; set; } = string.Empty;
}
