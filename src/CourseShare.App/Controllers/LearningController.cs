using CourseShare.App.Infrastructure.Http;
using CourseShare.App.ViewModels;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[Authorize]
public sealed class LearningController : Controller
{
    private readonly ILearningService _learningService;

    public LearningController(ILearningService learningService)
    {
        _learningService = learningService;
    }

    [HttpGet("/my-learning")]
    public IActionResult MyLearning() => View();

    [HttpGet("/learn/{courseSlug}/{lessonId:int?}")]
    public async Task<IActionResult> Learn(string courseSlug, CancellationToken cancellationToken)
    {
        var result = await _learningService.GetAccessibleCourseAsync(courseSlug, cancellationToken);
        return result.ToErrorPage() ?? View(new PageTitle(result.Value!.Title, courseSlug));
    }
}
