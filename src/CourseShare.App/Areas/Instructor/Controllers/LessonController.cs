using CourseShare.App.Controllers;
using CourseShare.Services.Applications;
using CourseShare.Services.Consts;
using CourseShare.Services.ViewModels._LessonViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Instructor.Controllers;

[Area("Instructor")]
[Authorize(Roles = RoleConst.InstructorOrAdmin)]
[Route("instructor/[controller]")]
public sealed class LessonController : BaseController
{
    private readonly ILessonService _lessonService;

    public LessonController(ILessonService lessonService)
    {
        _lessonService = lessonService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(Guid courseId)
    {
        var result = await _lessonService.GetListAsync(courseId, CurrentUserId, IsAdmin);
        return ViewOrError(result);
    }

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(Guid courseId)
    {
        var result = await _lessonService.GetListAsync(courseId, CurrentUserId, IsAdmin);
        return PartialOrError(result, "_ListLesson");
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create(Guid courseId)
    {
        var result = await _lessonService.GetForCreateAsync(courseId, CurrentUserId, IsAdmin);
        return ViewOrError(result);
    }

    [HttpPost("create")]
    [RequestSizeLimit(UploadConst.MaximumVideoRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadConst.MaximumVideoRequestBytes)]
    public async Task<IActionResult> Create(CreateLesson model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _lessonService.CreateAsync(model, CurrentUserId, IsAdmin);
        var data = new { RedirectUrl = $"/instructor/lesson?courseId={model.CourseId}" };
        return ToApiResponse(result, data, StatusCodes.Status201Created);
    }

    [HttpGet("edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _lessonService.GetForEditAsync(id, CurrentUserId, IsAdmin);
        return ViewOrError(result);
    }

    [HttpPost("edit")]
    [RequestSizeLimit(UploadConst.MaximumVideoRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadConst.MaximumVideoRequestBytes)]
    public async Task<IActionResult> Edit(UpdateLesson model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _lessonService.UpdateAsync(model, CurrentUserId, IsAdmin);
        var data = new { RedirectUrl = $"/instructor/lesson?courseId={result.Data}" };
        return ToApiResponse(result, data);
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteLesson model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _lessonService.DeleteAsync(model, CurrentUserId, IsAdmin);
        return ToApiResponse(result);
    }

    [HttpPost("reorder")]
    public async Task<IActionResult> Reorder([FromBody] ReorderLesson model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _lessonService.ReorderAsync(model, CurrentUserId, IsAdmin);
        return ToApiResponse(result);
    }
}
