using CourseShare.Services.Applications;
using CourseShare.Services.ViewModels.Clients._EnrollmentViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[Authorize]
[Route("[controller]")]
public sealed class EnrollmentController : BaseController
{
    private readonly IEnrollmentService _enrollmentService;

    public EnrollmentController(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateEnrollment model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _enrollmentService.CreateAsync(model, CurrentUserId, IsStudent, cancellationToken));
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteEnrollment model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _enrollmentService.DeleteAsync(model, CurrentUserId, cancellationToken));
    }
}
