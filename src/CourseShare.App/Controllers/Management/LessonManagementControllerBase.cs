using CourseShare.Services.Applications;
using CourseShare.Services.Consts;
using CourseShare.Services.ViewModels._LessonViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Management;

public abstract class LessonManagementControllerBase : ManagementControllerBase
{
    private readonly ILessonService _lessonService;

    protected LessonManagementControllerBase(ILessonService lessonService)
    {
        _lessonService = lessonService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(Guid courseId)
    {
        var result = await _lessonService.GetListAsync(courseId, CurrentUserId, IsAdmin);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return ViewOrError(result, ManagementViews.LessonIndex);
    }

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(Guid courseId)
    {
        var result = await _lessonService.GetListAsync(courseId, CurrentUserId, IsAdmin);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return PartialOrError(result, ManagementViews.LessonList);
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create(Guid courseId)
    {
        var result = await _lessonService.GetForCreateAsync(courseId, CurrentUserId, IsAdmin);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return ViewOrError(result, ManagementViews.LessonForm);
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
        var data = new { RedirectUrl = LessonListUrl(model.CourseId) };
        return ToApiResponse(result, data, StatusCodes.Status201Created);
    }

    [HttpGet("edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _lessonService.GetForEditAsync(id, CurrentUserId, IsAdmin);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return ViewOrError(result, ManagementViews.LessonForm);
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
        var data = new { RedirectUrl = LessonListUrl(result.Data) };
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

    private string LessonListUrl(Guid courseId)
    {
        return $"{ManagementBasePath}/lesson?courseId={courseId}";
    }
}
