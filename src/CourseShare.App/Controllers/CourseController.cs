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
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await _catalogService.GetFilterAsync(cancellationToken));

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListCatalogCourse query, CancellationToken cancellationToken) =>
        PartialOrError(await _catalogService.GetListAsync(query, cancellationToken), "_ListCourse");

    [HttpGet("detail/{slug}")]
    public async Task<IActionResult> Detail(string slug, CancellationToken cancellationToken) =>
        ViewOrError(await GetDetailAsync(slug, cancellationToken));

    [HttpGet("getdetail")]
    public async Task<IActionResult> GetDetail(string slug, CancellationToken cancellationToken)
    {
        var result = await GetDetailAsync(slug, cancellationToken);
        if (result.IsSuccess)
        {
            _recentlyViewedCourses.Add(result.Data!.Course.CourseId);
        }

        return PartialOrError(result, "_CourseDetail");
    }

    private Task<IResultData<CourseDetailPage>> GetDetailAsync(string slug, CancellationToken cancellationToken) =>
        _catalogService.GetDetailAsync(slug, CurrentUserIdOrNull, IsAdmin, IsStudent, cancellationToken);
}
