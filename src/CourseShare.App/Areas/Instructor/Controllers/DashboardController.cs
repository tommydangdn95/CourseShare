using CourseShare.App.Controllers;
using CourseShare.Services.Applications;
using CourseShare.Services.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Instructor.Controllers;

[Area("Instructor")]
[Authorize(Roles = RoleConst.InstructorOrAdmin)]
[Route("instructor")]
[Route("instructor/[controller]")]
public sealed class DashboardController : BaseController
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("getsummary")]
    public async Task<IActionResult> GetSummary()
    {
        var model = await _dashboardService.GetInstructorSummaryAsync(CurrentUserId);
        return PartialView("_DashboardSummary", model);
    }
}
