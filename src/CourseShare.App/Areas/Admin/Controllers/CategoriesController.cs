using CourseShare.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
[Route("admin/categories")]
public sealed class CategoriesController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View();
}
