using CourseShare.App.Infrastructure.Http;
using CourseShare.App.Infrastructure.Session;
using CourseShare.App.ViewModels.Courses;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Api;

[Route("api")]
[AllowAnonymous]
public sealed class CatalogApiController : ApiControllerBase
{
    private readonly ICourseCatalogService _catalogService;
    private readonly ICategoryService _categoryService;
    private readonly RecentlyViewedCourses _recentlyViewedCourses;

    public CatalogApiController(ICourseCatalogService catalogService, ICategoryService categoryService,
        RecentlyViewedCourses recentlyViewedCourses)
    {
        _catalogService = catalogService;
        _categoryService = categoryService;
        _recentlyViewedCourses = recentlyViewedCourses;
    }

    [HttpGet("home")]
    public async Task<IActionResult> GetHome(CancellationToken cancellationToken) =>
        SuccessResponse(await _catalogService.GetHomePageAsync(_recentlyViewedCourses.GetCourseIds(), cancellationToken));

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories(CancellationToken cancellationToken) =>
        SuccessResponse(await _categoryService.GetPublicCategoriesAsync(cancellationToken));

    [HttpGet("courses")]
    public async Task<IActionResult> SearchCourses([FromQuery] CourseSearchRequest request, CancellationToken cancellationToken) =>
        SuccessResponse(await _catalogService.SearchAsync(request.ToQuery(), cancellationToken));

    [HttpGet("courses/{slug}")]
    public async Task<IActionResult> GetCourse(string slug, CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetCourseDetailAsync(slug, cancellationToken);
        if (result.Succeeded)
        {
            _recentlyViewedCourses.Add(result.Value!.Course.Id);
        }

        return result.ToApiResult();
    }

    [HttpGet("instructors/{instructorId}")]
    public async Task<IActionResult> GetInstructor(string instructorId, CancellationToken cancellationToken) =>
        (await _catalogService.GetInstructorProfileAsync(instructorId, cancellationToken)).ToApiResult();
}
