using CourseShare.Services.Applications;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[Route("[controller]")]
public sealed class InstructorController : BaseController
{
    private readonly ICatalogService _catalogService;

    public InstructorController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet("detail/{id:guid}")]
    public async Task<IActionResult> Detail(Guid id)
    {
        var result = await _catalogService.GetInstructorAsync(id);
        return ViewOrError(result);
    }

    [HttpGet("getdetail")]
    public async Task<IActionResult> GetDetail(Guid id)
    {
        var result = await _catalogService.GetInstructorAsync(id);
        return PartialOrError(result, "_InstructorDetail");
    }
}
