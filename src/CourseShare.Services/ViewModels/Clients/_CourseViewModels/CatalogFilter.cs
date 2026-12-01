using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class CatalogFilter
{
    public List<SelectListItem> CategoryOptions { get; set; } = new();
    public List<SelectListItem> LevelOptions { get; set; } = new();
    public List<SelectListItem> SortOptions { get; set; } = new();
}
