using CourseShare.App.Controllers;
using CourseShare.Services.Applications;
using CourseShare.Services.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleConst.Admin)]
[Route("admin")]
[Route("admin/[controller]")]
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
        var model = await _dashboardService.GetAdminSummaryAsync();
        return PartialView("_DashboardSummary", model);
    }
}
