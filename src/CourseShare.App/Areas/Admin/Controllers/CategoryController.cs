using CourseShare.App.Controllers;
using CourseShare.Services.Applications;
using CourseShare.Services.Consts;
using CourseShare.Services.ViewModels._CategoryViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleConst.Admin)]
[Route("admin/[controller]")]
public sealed class CategoryController : BaseController
{
    private const string CategoryFormPartial = "_CategoryForm";

    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet("")]
    public IActionResult Index() => View();

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListCategory query, CancellationToken cancellationToken) =>
        PartialOrError(await _categoryService.GetListAsync(query, cancellationToken), "_ListCategory");

    [HttpGet("create")]
    public IActionResult Create() => PartialView(CategoryFormPartial, new CreateCategory());

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateCategory model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _categoryService.CreateAsync(model, CurrentUserId, cancellationToken);
        return ToApiResponse(result, StatusCodes.Status201Created);
    }

    [HttpGet("edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken) =>
        PartialOrError(await _categoryService.GetForEditAsync(id, cancellationToken), CategoryFormPartial);

    [HttpPost("edit")]
    public async Task<IActionResult> Edit(UpdateCategory model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _categoryService.UpdateAsync(model, CurrentUserId, cancellationToken);
        return ToApiResponse(result);
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteCategory model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _categoryService.DeleteAsync(model, CurrentUserId, cancellationToken);
        return ToApiResponse(result);
    }
}
