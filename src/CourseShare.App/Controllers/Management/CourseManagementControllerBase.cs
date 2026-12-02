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
    public async Task<IActionResult> Index()
    {
        var model = await _courseService.GetListFilterAsync(IsAdmin);
        return View(ManagementViews.CourseIndex, model);
    }

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListCourse query)
    {
        var result = await _courseService.GetListAsync(query, CurrentUserId, IsAdmin);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return PartialOrError(result, ManagementViews.CourseList);
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        var model = await _courseService.GetForCreateAsync(IsAdmin);
        model.ManagementBasePath = ManagementBasePath;
        return View(ManagementViews.CourseForm, model);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateCourse model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _courseService.CreateAsync(model, CurrentUserId, IsAdmin);
        var data = new { CourseId = result.Data, RedirectUrl = LessonListUrl(result.Data) };
        return ToApiResponse(result, data, StatusCodes.Status201Created);
    }

    [HttpGet("edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _courseService.GetForEditAsync(id, CurrentUserId, IsAdmin);
        if (result.Data is not null)
        {
            result.Data.ManagementBasePath = ManagementBasePath;
        }

        return ViewOrError(result, ManagementViews.CourseForm);
    }

    [HttpPost("edit")]
    public async Task<IActionResult> Edit(UpdateCourse model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _courseService.UpdateAsync(model, CurrentUserId, IsAdmin);
        var data = new { RedirectUrl = $"{ManagementBasePath}/course/edit/{model.CourseId}" };
        return ToApiResponse(result, data);
    }

    [HttpPost("updatestatus")]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateCourseStatus model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _courseService.UpdateStatusAsync(model, CurrentUserId, IsAdmin);
        return ToApiResponse(result);
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteCourse model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _courseService.DeleteAsync(model, CurrentUserId, IsAdmin);
        return ToApiResponse(result);
    }

    private string LessonListUrl(Guid courseId)
    {
        return $"{ManagementBasePath}/lesson?courseId={courseId}";
    }
}
