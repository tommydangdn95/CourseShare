using CourseShare.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
[Route("admin/users")]
public sealed class UsersController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View();
}
