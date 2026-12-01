using CourseShare.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Instructor.Controllers;

[Area("Instructor")]
[Authorize(Roles = Roles.InstructorOrAdmin)]
public sealed class DashboardController : Controller
{
    private const string CourseListPath = "/instructor/courses";

    public IActionResult Index() => LocalRedirect(CourseListPath);
}
