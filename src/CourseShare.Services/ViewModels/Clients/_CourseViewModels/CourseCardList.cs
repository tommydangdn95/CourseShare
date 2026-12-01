using CourseShare.Services.Dtos;

namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class CourseCardList
{
    public List<CourseCardViewItem> Items { get; set; } = new();
    public Paging Paging { get; set; } = Paging.Empty;
    public bool HasFilter { get; set; }
}
