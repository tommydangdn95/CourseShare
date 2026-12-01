using CourseShare.App.Infrastructure.Http;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Api;

[Route("api")]
[AllowAnonymous]
public sealed class CatalogApiController : ApiControllerBase
{
    private readonly ICategoryService _categoryService;

    public CatalogApiController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories(CancellationToken cancellationToken) =>
        SuccessResponse(await _categoryService.GetPublicCategoriesAsync(cancellationToken));
}
