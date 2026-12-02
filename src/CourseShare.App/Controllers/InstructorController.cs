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
    public async Task<IActionResult> Detail(Guid id) =>
        ViewOrError(await _catalogService.GetInstructorAsync(id));

    [HttpGet("getdetail")]
    public async Task<IActionResult> GetDetail(Guid id) =>
        PartialOrError(await _catalogService.GetInstructorAsync(id), "_InstructorDetail");
}
