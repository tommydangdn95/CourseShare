namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class InstructorDetail
{
    public Guid InstructorId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public List<CourseCardViewItem> Courses { get; set; } = new();
}
