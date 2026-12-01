using CourseShare.App.ViewModels.Fragments;
using CourseShare.Service.Dtos.Enrollments;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Fragments;

[Authorize]
[Route("fragments")]
public sealed class LearningFragmentsController : FragmentControllerBase
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly ILearningService _learningService;

    public LearningFragmentsController(IEnrollmentService enrollmentService, ILearningService learningService)
    {
        _enrollmentService = enrollmentService;
        _learningService = learningService;
    }

    [HttpGet("my-learning")]
    public async Task<IActionResult> MyLearning([FromQuery(Name = "status")] MyLearningFilter filter,
        CancellationToken cancellationToken)
    {
        var page = await _enrollmentService.GetMyLearningAsync(filter, cancellationToken);
        return Fragment("Learning/_MyLearning", new MyLearningViewModel(page, filter));
    }

    [HttpGet("learn/{courseSlug}/{lessonId:int?}")]
    public async Task<IActionResult> Learn(string courseSlug, int? lessonId, CancellationToken cancellationToken) =>
        FragmentOrError(await _learningService.GetLearningPageAsync(courseSlug, lessonId, cancellationToken),
            "Learning/_Learn", learningPage => learningPage);
}
