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
    public async Task<IActionResult> Index(Guid courseId, CancellationToken cancellationToken)
    {
        var result = await _lessonService.GetListAsync(courseId, CurrentUserId, IsAdmin, cancellationToken);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return ViewOrError(result, ManagementViews.LessonIndex);
    }

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(Guid courseId, CancellationToken cancellationToken)
    {
        var result = await _lessonService.GetListAsync(courseId, CurrentUserId, IsAdmin, cancellationToken);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return PartialOrError(result, ManagementViews.LessonList);
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create(Guid courseId, CancellationToken cancellationToken)
    {
        var result = await _lessonService.GetForCreateAsync(courseId, CurrentUserId, IsAdmin, cancellationToken);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return ViewOrError(result, ManagementViews.LessonForm);
    }

    [HttpPost("create")]
    [RequestSizeLimit(UploadConst.MaximumVideoRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadConst.MaximumVideoRequestBytes)]
    public async Task<IActionResult> Create(CreateLesson model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _lessonService.CreateAsync(model, CurrentUserId, IsAdmin, cancellationToken);
        return ToApiResponse(result, () => new { RedirectUrl = LessonListUrl(model.CourseId) }, StatusCodes.Status201Created);
    }

    [HttpGet("edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        var result = await _lessonService.GetForEditAsync(id, CurrentUserId, IsAdmin, cancellationToken);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return ViewOrError(result, ManagementViews.LessonForm);
    }

    [HttpPost("edit")]
    [RequestSizeLimit(UploadConst.MaximumVideoRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadConst.MaximumVideoRequestBytes)]
    public async Task<IActionResult> Edit(UpdateLesson model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _lessonService.UpdateAsync(model, CurrentUserId, IsAdmin, cancellationToken);
        return ToApiResponse(result, () => new { RedirectUrl = LessonListUrl(result.Data) });
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteLesson model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _lessonService.DeleteAsync(model, CurrentUserId, IsAdmin, cancellationToken));
    }

    [HttpPost("reorder")]
    public async Task<IActionResult> Reorder([FromBody] ReorderLesson model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _lessonService.ReorderAsync(model, CurrentUserId, IsAdmin, cancellationToken));
    }

    private string LessonListUrl(Guid courseId) => $"{ManagementBasePath}/lesson?courseId={courseId}";
}
