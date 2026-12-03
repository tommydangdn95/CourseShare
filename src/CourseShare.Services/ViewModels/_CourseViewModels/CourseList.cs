using CourseShare.Services.Dtos;

namespace CourseShare.Services.ViewModels._CourseViewModels;

public class CourseList
{
    public List<CourseViewItem> Items { get; set; } = new();
    public Paging Paging { get; set; } = Paging.Empty;
    public bool ShowInstructor { get; set; }
    public bool HasFilter { get; set; }
}
