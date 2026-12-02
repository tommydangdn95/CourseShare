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
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList()
    {
        var recentlyViewedCourseIds = _recentlyViewedCourses.GetCourseIds();
        var model = await _catalogService.GetHomeAsync(recentlyViewedCourseIds);
        return PartialView("_HomeSections", model);
    }
}
