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
    public async Task<IActionResult> Detail(Guid id, CancellationToken cancellationToken) =>
        ViewOrError(await _catalogService.GetInstructorAsync(id, cancellationToken));

    [HttpGet("getdetail")]
    public async Task<IActionResult> GetDetail(Guid id, CancellationToken cancellationToken) =>
        PartialOrError(await _catalogService.GetInstructorAsync(id, cancellationToken), "_InstructorDetail");
}
