using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.ViewModels._UserViewModels;

public class UserListFilter
{
    public List<SelectListItem> RoleOptions { get; set; } = new();
    public List<SelectListItem> StatusOptions { get; set; } = new();
    public CreateUser CreateUser { get; set; } = new();
}
