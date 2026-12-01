using CourseShare.Services.Applications;
using CourseShare.Services.ViewModels.Clients._LearningViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[Authorize]
[Route("[controller]")]
public sealed class LearningController : BaseController
{
    private readonly ILearningService _learningService;

    public LearningController(ILearningService learningService)
    {
        _learningService = learningService;
    }

    [HttpGet("")]
    public IActionResult Index() => View();

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListLearning query, CancellationToken cancellationToken) =>
        PartialOrError(await _learningService.GetListAsync(query, CurrentUserId, cancellationToken), "_ListLearning");

    [HttpGet("learn/{slug}/{lessonId:guid?}")]
    public async Task<IActionResult> Learn(string slug, CancellationToken cancellationToken) =>
        ViewOrError(await _learningService.GetCourseAsync(slug, CurrentUserId, IsAdmin, cancellationToken));

    [HttpGet("getlesson")]
    public async Task<IActionResult> GetLesson(GetLearningLesson query, CancellationToken cancellationToken) =>
        PartialOrError(await _learningService.GetLessonAsync(query, CurrentUserId, IsAdmin, cancellationToken), "_Lesson");

    [HttpPost("complete")]
    public async Task<IActionResult> Complete([FromBody] UpdateLessonProgress model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _learningService.CompleteAsync(model, CurrentUserId, cancellationToken));
    }

    [HttpPost("uncomplete")]
    public async Task<IActionResult> Uncomplete([FromBody] UpdateLessonProgress model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _learningService.UncompleteAsync(model, CurrentUserId, cancellationToken));
    }
}
