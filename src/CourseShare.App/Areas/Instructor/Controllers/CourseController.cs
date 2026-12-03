using CourseShare.App.Controllers;
using CourseShare.Services.Applications;
using CourseShare.Services.Consts;
using CourseShare.Services.ViewModels._CourseViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Instructor.Controllers;

[Area("Instructor")]
[Authorize(Roles = RoleConst.InstructorOrAdmin)]
[Route("instructor/[controller]")]
public sealed class CourseController : BaseController
{
    private readonly ICourseService _courseService;

    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var model = await _courseService.GetListFilterAsync(IsAdmin);
        return View(model);
    }

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListCourse query)
    {
        var result = await _courseService.GetListAsync(query, CurrentUserId, IsAdmin);
        return PartialOrError(result, "_ListCourse");
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        var model = await _courseService.GetForCreateAsync(IsAdmin);
        return View(model);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateCourse model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _courseService.CreateAsync(model, CurrentUserId, IsAdmin);
        var data = new { CourseId = result.Data, RedirectUrl = $"/instructor/lesson?courseId={result.Data}" };
        return ToApiResponse(result, data, StatusCodes.Status201Created);
    }

    [HttpGet("edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _courseService.GetForEditAsync(id, CurrentUserId, IsAdmin);
        return ViewOrError(result);
    }

    [HttpPost("edit")]
    public async Task<IActionResult> Edit(UpdateCourse model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _courseService.UpdateAsync(model, CurrentUserId, IsAdmin);
        var data = new { RedirectUrl = $"/instructor/course/edit/{model.CourseId}" };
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
}
