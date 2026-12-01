using CourseShare.Services.Applications;
using CourseShare.Services.ViewModels._CourseViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Management;

public abstract class CourseManagementControllerBase : ManagementControllerBase
{
    private readonly ICourseService _courseService;

    protected CourseManagementControllerBase(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(ManagementViews.CourseIndex, await _courseService.GetListFilterAsync(IsAdmin, cancellationToken));

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListCourse query, CancellationToken cancellationToken)
    {
        var result = await _courseService.GetListAsync(query, CurrentUserId, IsAdmin, cancellationToken);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return PartialOrError(result, ManagementViews.CourseList);
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = await _courseService.GetForCreateAsync(IsAdmin, cancellationToken);
        model.ManagementBasePath = ManagementBasePath;
        return View(ManagementViews.CourseForm, model);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateCourse model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _courseService.CreateAsync(model, CurrentUserId, IsAdmin, cancellationToken);
        return ToApiResponse(result, () => new { CourseId = result.Data, RedirectUrl = LessonListUrl(result.Data) },
            StatusCodes.Status201Created);
    }

    [HttpGet("edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        var result = await _courseService.GetForEditAsync(id, CurrentUserId, IsAdmin, cancellationToken);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return ViewOrError(result, ManagementViews.CourseForm);
    }

    [HttpPost("edit")]
    public async Task<IActionResult> Edit(UpdateCourse model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _courseService.UpdateAsync(model, CurrentUserId, IsAdmin, cancellationToken);
        return ToApiResponse(result, () => new { RedirectUrl = $"{ManagementBasePath}/course/edit/{model.CourseId}" });
    }

    [HttpPost("updatestatus")]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateCourseStatus model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _courseService.UpdateStatusAsync(model, CurrentUserId, IsAdmin, cancellationToken));
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteCourse model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _courseService.DeleteAsync(model, CurrentUserId, IsAdmin, cancellationToken));
    }

    private string LessonListUrl(Guid courseId) => $"{ManagementBasePath}/lesson?courseId={courseId}";
}
