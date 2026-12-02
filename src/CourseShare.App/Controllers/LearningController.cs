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
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListLearning query)
    {
        var result = await _learningService.GetListAsync(query, CurrentUserId);
        return PartialOrError(result, "_ListLearning");
    }

    [HttpGet("learn/{slug}/{lessonId:guid?}")]
    public async Task<IActionResult> Learn(string slug)
    {
        var result = await _learningService.GetCourseAsync(slug, CurrentUserId, IsAdmin);
        return ViewOrError(result);
    }

    [HttpGet("getlesson")]
    public async Task<IActionResult> GetLesson(GetLearningLesson query)
    {
        var result = await _learningService.GetLessonAsync(query, CurrentUserId, IsAdmin);
        return PartialOrError(result, "_Lesson");
    }

    [HttpPost("complete")]
    public async Task<IActionResult> Complete([FromBody] UpdateLessonProgress model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _learningService.CompleteAsync(model, CurrentUserId);
        return ToApiResponse(result);
    }

    [HttpPost("uncomplete")]
    public async Task<IActionResult> Uncomplete([FromBody] UpdateLessonProgress model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _learningService.UncompleteAsync(model, CurrentUserId);
        return ToApiResponse(result);
    }
}
