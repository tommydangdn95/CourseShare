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
    public async Task<IActionResult> Index()
    {
        var model = await _catalogService.GetFilterAsync();
        return View(model);
    }

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListCatalogCourse query)
    {
        var result = await _catalogService.GetListAsync(query);
        return PartialOrError(result, "_ListCourse");
    }

    [HttpGet("detail/{slug}")]
    public async Task<IActionResult> Detail(string slug)
    {
        var result = await GetDetailAsync(slug);
        return ViewOrError(result);
    }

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

    private Task<IResultData<CourseDetailPage>> GetDetailAsync(string slug)
    {
        return _catalogService.GetDetailAsync(slug, CurrentUserIdOrNull, IsAdmin, IsStudent);
    }
}
