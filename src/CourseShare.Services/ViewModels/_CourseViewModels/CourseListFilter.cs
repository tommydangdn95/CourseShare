using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.ViewModels._CourseViewModels;

public class CourseListFilter
{
    public List<SelectListItem> StatusOptions { get; set; } = new();
    public List<SelectListItem> InstructorOptions { get; set; } = new();
    public bool ShowInstructorFilter { get; set; }
}
