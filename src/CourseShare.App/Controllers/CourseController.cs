using CourseShare.App.Infrastructure.Session;
using CourseShare.Services.Applications;
using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels.Clients._CourseViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[Route("[controller]")]
public sealed class CourseController : BaseController
{
    private readonly ICatalogService _catalogService;
    private readonly RecentlyViewedCourses _recentlyViewedCourses;

    public CourseController(ICatalogService catalogService, RecentlyViewedCourses recentlyViewedCourses)
    {
        _catalogService = catalogService;
        _recentlyViewedCourses = recentlyViewedCourses;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index() =>
        View(await _catalogService.GetFilterAsync());

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListCatalogCourse query) =>
        PartialOrError(await _catalogService.GetListAsync(query), "_ListCourse");

    [HttpGet("detail/{slug}")]
    public async Task<IActionResult> Detail(string slug) =>
        ViewOrError(await GetDetailAsync(slug));

    [HttpGet("getdetail")]
    public async Task<IActionResult> GetDetail(string slug)
    {
        var result = await GetDetailAsync(slug);
        if (result.IsSuccess)
        {
            _recentlyViewedCourses.Add(result.Data!.Course.CourseId);
        }

        return PartialOrError(result, "_CourseDetail");
    }

    private Task<IResultData<CourseDetailPage>> GetDetailAsync(string slug) =>
        _catalogService.GetDetailAsync(slug, CurrentUserIdOrNull, IsAdmin, IsStudent);
}
