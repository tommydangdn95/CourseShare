using CourseShare.Services.Dtos;

namespace CourseShare.Services.ViewModels._CategoryViewModels;

public class CategoryList
{
    public List<CategoryViewItem> Items { get; set; } = new();
    public Paging Paging { get; set; } = Paging.Empty;
    public string? Keyword { get; set; }
}
