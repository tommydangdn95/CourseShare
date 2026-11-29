using CourseShare.App.Infrastructure.Http;
using CourseShare.App.ViewModels;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

public sealed class CoursesController : Controller
{
    private readonly ICourseCatalogService _catalogService;

    public CoursesController(ICourseCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet("/courses")]
    public IActionResult Index() => View();

    [HttpGet("/courses/{slug}")]
    public async Task<IActionResult> Detail(string slug, CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetCourseDetailAsync(slug, cancellationToken);
        return result.ToErrorPage() ?? View(new PageTitle(result.Value!.Course.Title, slug));
    }

    [HttpGet("/instructors/{instructorId}")]
    public async Task<IActionResult> Instructor(string instructorId, CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetInstructorProfileAsync(instructorId, cancellationToken);
        return result.ToErrorPage() ?? View(new PageTitle(result.Value!.FullName, instructorId));
    }
}
