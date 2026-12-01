using CourseShare.App.Infrastructure.Presentation;
using CourseShare.App.Infrastructure.Session;
using CourseShare.App.ViewModels.Courses;
using CourseShare.App.ViewModels.Fragments;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Fragments;

[AllowAnonymous]
[Route("fragments")]
public sealed class CatalogFragmentsController : FragmentControllerBase
{
    private readonly ICourseCatalogService _catalogService;
    private readonly RecentlyViewedCourses _recentlyViewedCourses;
    private readonly ICurrentUser _currentUser;

    public CatalogFragmentsController(ICourseCatalogService catalogService, RecentlyViewedCourses recentlyViewedCourses,
        ICurrentUser currentUser)
    {
        _catalogService = catalogService;
        _recentlyViewedCourses = recentlyViewedCourses;
        _currentUser = currentUser;
    }

    [HttpGet("home")]
    public async Task<IActionResult> Home(CancellationToken cancellationToken) =>
        Fragment("Catalog/_Home", await _catalogService.GetHomePageAsync(_recentlyViewedCourses.GetCourseIds(), cancellationToken));

    [HttpGet("courses")]
    public async Task<IActionResult> Courses([FromQuery] CourseSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _catalogService.SearchAsync(request.ToQuery(), cancellationToken);
        return Fragment("Catalog/_CourseResults", new CourseSearchResultViewModel(result, request.Keyword));
    }

    [HttpGet("courses/{slug}")]
    public async Task<IActionResult> CourseDetail(string slug, CancellationToken cancellationToken)
    {
        var result = await _catalogService.GetCourseDetailAsync(slug, cancellationToken);
        if (result.Succeeded)
        {
            _recentlyViewedCourses.Add(result.Value!.Course.Id);
        }

        var manageBasePath = ManagementArea.BasePathForCurrentUser(_currentUser);
        return FragmentOrError(result, "Catalog/_CourseDetail", detail => new CourseDetailViewModel(detail, manageBasePath));
    }

    [HttpGet("instructors/{instructorId}")]
    public async Task<IActionResult> Instructor(string instructorId, CancellationToken cancellationToken) =>
        FragmentOrError(await _catalogService.GetInstructorProfileAsync(instructorId, cancellationToken),
            "Catalog/_InstructorProfile", profile => profile);
}
