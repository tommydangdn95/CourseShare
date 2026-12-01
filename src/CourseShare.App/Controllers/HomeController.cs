using CourseShare.App.Infrastructure.Session;
using CourseShare.Services.Applications;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[Route("")]
[Route("[controller]")]
public sealed class HomeController : BaseController
{
    private readonly ICatalogService _catalogService;
    private readonly RecentlyViewedCourses _recentlyViewedCourses;

    public HomeController(ICatalogService catalogService, RecentlyViewedCourses recentlyViewedCourses)
    {
        _catalogService = catalogService;
        _recentlyViewedCourses = recentlyViewedCourses;
    }

    [HttpGet("")]
    public IActionResult Index() => View();

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(CancellationToken cancellationToken) =>
        PartialView("_HomeSections", await _catalogService.GetHomeAsync(_recentlyViewedCourses.GetCourseIds(), cancellationToken));
}
