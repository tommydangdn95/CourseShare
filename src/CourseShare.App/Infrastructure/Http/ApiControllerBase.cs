using CourseShare.Service.Common;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Infrastructure.Http;

[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult SuccessResponse(object? data = null, string? message = null) =>
        Ok(new ApiResponse(true, message, data));

    protected IActionResult ResultResponse(Result result, Func<object?> dataOnSuccess) =>
        result.Succeeded ? SuccessResponse(dataOnSuccess(), result.Message) : result.ToApiResult();

    protected IActionResult RedirectResponseTo(string? requestedUrl, Result result) =>
        ResultResponse(result, () => new RedirectResponse(Url.LocalUrlOrHome(requestedUrl)));
}
