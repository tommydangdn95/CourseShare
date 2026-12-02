using CourseShare.Services.Dtos;

namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class CourseCardList
{
    public CourseGrid Grid { get; set; } = new();
    public Paging Paging { get; set; } = Paging.Empty;
    public string Summary { get; set; } = string.Empty;
}
