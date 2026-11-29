using CourseShare.App.Infrastructure.Http;
using CourseShare.App.ViewModels.Courses;
using CourseShare.App.ViewModels.Lessons;
using CourseShare.Domain.Common;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Api.Manage;

[Route("api/manage")]
[Authorize(Roles = Roles.InstructorOrAdmin)]
public sealed class ManageCoursesApiController : ApiControllerBase
{
    private readonly ICourseManagementService _courseService;
    private readonly ILessonManagementService _lessonService;

    public ManageCoursesApiController(ICourseManagementService courseService, ILessonManagementService lessonService)
    {
        _courseService = courseService;
        _lessonService = lessonService;
    }

    [HttpGet("courses")]
    public async Task<IActionResult> GetCourses([FromQuery] ManagedCourseSearchRequest request, CancellationToken cancellationToken) =>
        SuccessResponse(await _courseService.GetCoursesAsync(request.ToQuery(), cancellationToken));

    [HttpGet("courses/{courseId:int}")]
    public async Task<IActionResult> GetCourse(int courseId, CancellationToken cancellationToken) =>
        (await _courseService.GetCourseAsync(courseId, cancellationToken)).ToApiResult();

    [HttpPost("courses")]
    [RequestSizeLimit(UploadLimits.ImageRequestBytes)]
    public async Task<IActionResult> CreateCourse([FromForm] CourseRequest request, CancellationToken cancellationToken) =>
        (await _courseService.CreateAsync(request.ToInput(), cancellationToken)).ToApiResult();

    [HttpPut("courses/{courseId:int}")]
    [RequestSizeLimit(UploadLimits.ImageRequestBytes)]
    public async Task<IActionResult> UpdateCourse(int courseId, [FromForm] CourseRequest request,
        CancellationToken cancellationToken) =>
        (await _courseService.UpdateAsync(courseId, request.ToInput(), cancellationToken)).ToApiResult();

    [HttpDelete("courses/{courseId:int}")]
    public async Task<IActionResult> DeleteCourse(int courseId, [FromQuery] bool confirmed, CancellationToken cancellationToken) =>
        (await _courseService.DeleteAsync(courseId, confirmed, cancellationToken)).ToApiResult();

    [HttpPost("courses/{courseId:int}/status")]
    public async Task<IActionResult> ChangeStatus(int courseId, CourseStatusRequest request, CancellationToken cancellationToken) =>
        (await _courseService.ChangeStatusAsync(courseId, request.Status, cancellationToken)).ToApiResult();

    [HttpGet("instructors")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> GetInstructors(CancellationToken cancellationToken) =>
        SuccessResponse(await _courseService.GetInstructorOptionsAsync(cancellationToken));

    [HttpGet("courses/{courseId:int}/lessons")]
    public async Task<IActionResult> GetLessons(int courseId, CancellationToken cancellationToken) =>
        (await _lessonService.GetLessonsAsync(courseId, cancellationToken)).ToApiResult();

    [HttpPost("courses/{courseId:int}/lessons")]
    [RequestSizeLimit(UploadLimits.VideoRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadLimits.VideoRequestBytes)]
    public async Task<IActionResult> CreateLesson(int courseId, [FromForm] LessonRequest request,
        CancellationToken cancellationToken) =>
        (await _lessonService.CreateAsync(courseId, request.ToInput(), cancellationToken)).ToApiResult();

    [HttpPut("courses/{courseId:int}/lessons/order")]
    public async Task<IActionResult> ReorderLessons(int courseId, LessonOrderRequest request, CancellationToken cancellationToken) =>
        (await _lessonService.ReorderAsync(courseId, request.LessonIds, cancellationToken)).ToApiResult();

    [HttpGet("lessons/{lessonId:int}")]
    public async Task<IActionResult> GetLesson(int lessonId, CancellationToken cancellationToken) =>
        (await _lessonService.GetLessonAsync(lessonId, cancellationToken)).ToApiResult();

    [HttpPut("lessons/{lessonId:int}")]
    [RequestSizeLimit(UploadLimits.VideoRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadLimits.VideoRequestBytes)]
    public async Task<IActionResult> UpdateLesson(int lessonId, [FromForm] LessonRequest request,
        CancellationToken cancellationToken) =>
        (await _lessonService.UpdateAsync(lessonId, request.ToInput(), cancellationToken)).ToApiResult();

    [HttpDelete("lessons/{lessonId:int}")]
    public async Task<IActionResult> DeleteLesson(int lessonId, CancellationToken cancellationToken) =>
        (await _lessonService.DeleteAsync(lessonId, cancellationToken)).ToApiResult();
}
