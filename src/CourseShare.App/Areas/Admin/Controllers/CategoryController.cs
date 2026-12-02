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
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListCategory query)
    {
        var result = await _categoryService.GetListAsync(query);
        return PartialOrError(result, "_ListCategory");
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        var model = new CreateCategory();
        return PartialView(CategoryFormPartial, model);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateCategory model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _categoryService.CreateAsync(model, CurrentUserId);
        return ToApiResponse(result, StatusCodes.Status201Created);
    }

    [HttpGet("edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _categoryService.GetForEditAsync(id);
        return PartialOrError(result, CategoryFormPartial);
    }

    [HttpPost("edit")]
    public async Task<IActionResult> Edit(UpdateCategory model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _categoryService.UpdateAsync(model, CurrentUserId);
        return ToApiResponse(result);
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteCategory model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _categoryService.DeleteAsync(model, CurrentUserId);
        return ToApiResponse(result);
    }
}
