using CourseShare.App.Infrastructure.Presentation;
using CourseShare.App.ViewModels.Courses;
using CourseShare.App.ViewModels.Fragments;
using CourseShare.Domain.Common;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Fragments;

[Authorize(Roles = Roles.InstructorOrAdmin)]
[Route("fragments/manage")]
public sealed class ManageFragmentsController : FragmentControllerBase
{
    private readonly ICourseManagementService _courseService;
    private readonly ILessonManagementService _lessonService;
    private readonly ICurrentUser _currentUser;

    public ManageFragmentsController(ICourseManagementService courseService, ILessonManagementService lessonService,
        ICurrentUser currentUser)
    {
        _courseService = courseService;
        _lessonService = lessonService;
        _currentUser = currentUser;
    }

    [HttpGet("courses")]
    public async Task<IActionResult> Courses([FromQuery] ManagedCourseSearchRequest request, [FromQuery(Name = "area")] string? requestedArea,
        CancellationToken cancellationToken)
    {
        var result = await _courseService.GetCoursesAsync(request.ToQuery(), cancellationToken);
        var areaBasePath = ManagementArea.BasePathFor(requestedArea, _currentUser);
        return Fragment("Manage/_CourseTable", new ManagedCourseTableViewModel(result, areaBasePath, _currentUser.IsAdmin));
    }

    [HttpGet("courses/{courseId:int}/lessons")]
    public async Task<IActionResult> Lessons(int courseId, [FromQuery(Name = "area")] string? requestedArea, CancellationToken cancellationToken)
    {
        var areaBasePath = ManagementArea.BasePathFor(requestedArea, _currentUser);
        return FragmentOrError(await _lessonService.GetLessonsAsync(courseId, cancellationToken),
            "Manage/_LessonTable", lessonList => new LessonTableViewModel(lessonList, areaBasePath));
    }
}
