using CourseShare.App.Infrastructure.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[AllowAnonymous]
[IgnoreAntiforgeryToken]
[ApiExplorerSettings(IgnoreApi = true)]
public sealed class ErrorController : Controller
{
    private readonly ILogger<ErrorController> _logger;

    public ErrorController(ILogger<ErrorController> logger)
    {
        _logger = logger;
    }

    [Route("error/{statusCode:int}")]
    public IActionResult Index(int statusCode)
    {
        var originalPath = LogUnhandledExceptionAndGetPath() ?? GetReExecutedPath();
        Response.StatusCode = statusCode;

        if (IsApiError(originalPath))
        {
            return Json(new ApiResponse(false, ApiErrorMessages.ForStatusCode(statusCode)));
        }

        return View(statusCode);
    }

    private string? LogUnhandledExceptionAndGetPath()
    {
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionFeature is null)
        {
            return null;
        }

        _logger.LogError(exceptionFeature.Error, "Unhandled exception at {Path}", exceptionFeature.Path);
        return exceptionFeature.Path;
    }

    private string? GetReExecutedPath() =>
        HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;

    private bool IsApiError(string? originalPath) =>
        (originalPath is not null && HttpRequestExtensions.IsApiPath(originalPath)) || Request.IsApiRequest();
}
