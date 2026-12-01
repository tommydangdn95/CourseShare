using CourseShare.App.Infrastructure.Http;
using CourseShare.App.ViewModels.Enrollments;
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

    [HttpPost("learn/lessons/{lessonId:int}/complete")]
    public async Task<IActionResult> CompleteLesson(int lessonId, CancellationToken cancellationToken) =>
        (await _learningService.SetLessonCompletionAsync(lessonId, isCompleted: true, cancellationToken)).ToApiResult();

    [HttpDelete("learn/lessons/{lessonId:int}/complete")]
    public async Task<IActionResult> UncompleteLesson(int lessonId, CancellationToken cancellationToken) =>
        (await _learningService.SetLessonCompletionAsync(lessonId, isCompleted: false, cancellationToken)).ToApiResult();
}
