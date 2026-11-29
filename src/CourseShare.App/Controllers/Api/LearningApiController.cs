using CourseShare.App.Infrastructure.Http;
using CourseShare.App.ViewModels.Enrollments;
using CourseShare.Service.Dtos.Enrollments;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Api;

[Route("api")]
[Authorize]
public sealed class LearningApiController : ApiControllerBase
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly ILearningService _learningService;

    public LearningApiController(IEnrollmentService enrollmentService, ILearningService learningService)
    {
        _enrollmentService = enrollmentService;
        _learningService = learningService;
    }

    [HttpPost("enrollments")]
    public async Task<IActionResult> Enroll(EnrollmentRequest request, CancellationToken cancellationToken) =>
        (await _enrollmentService.EnrollAsync(request.CourseId, cancellationToken)).ToApiResult();

    [HttpDelete("enrollments/{courseId:int}")]
    public async Task<IActionResult> CancelEnrollment(int courseId, CancellationToken cancellationToken) =>
        (await _enrollmentService.CancelAsync(courseId, cancellationToken)).ToApiResult();

    [HttpGet("my-learning")]
    public async Task<IActionResult> GetMyLearning([FromQuery(Name = "status")] MyLearningFilter filter,
        CancellationToken cancellationToken) =>
        SuccessResponse(await _enrollmentService.GetMyLearningAsync(filter, cancellationToken));

    [HttpGet("learn/{courseSlug}/{lessonId:int?}")]
    public async Task<IActionResult> GetLearningPage(string courseSlug, int? lessonId, CancellationToken cancellationToken) =>
        (await _learningService.GetLearningPageAsync(courseSlug, lessonId, cancellationToken)).ToApiResult();

    [HttpPost("learn/lessons/{lessonId:int}/complete")]
    public async Task<IActionResult> CompleteLesson(int lessonId, CancellationToken cancellationToken) =>
        (await _learningService.SetLessonCompletionAsync(lessonId, isCompleted: true, cancellationToken)).ToApiResult();

    [HttpDelete("learn/lessons/{lessonId:int}/complete")]
    public async Task<IActionResult> UncompleteLesson(int lessonId, CancellationToken cancellationToken) =>
        (await _learningService.SetLessonCompletionAsync(lessonId, isCompleted: false, cancellationToken)).ToApiResult();
}
