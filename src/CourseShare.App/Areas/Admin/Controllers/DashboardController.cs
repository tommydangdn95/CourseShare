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
    public IActionResult Index() => View();

    [HttpGet("getsummary")]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken) =>
        PartialView("_DashboardSummary", await _dashboardService.GetAdminSummaryAsync(cancellationToken));
}
