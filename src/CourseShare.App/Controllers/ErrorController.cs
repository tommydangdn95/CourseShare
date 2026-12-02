using CourseShare.App.Infrastructure.Http;
using CourseShare.Services.Dtos.Apis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[AllowAnonymous]
[IgnoreAntiforgeryToken]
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
        LogUnhandledException();
        Response.StatusCode = statusCode;

        if (Request.IsAjaxRequest())
        {
            var message = ErrorMessages.ForStatusCode(statusCode);
            var errorResponse = new ApiErrorResponse
            {
                IsSuccess = false,
                Message = message,
                StatusCode = statusCode
            };
            return Json(errorResponse);
        }

        return View(statusCode);
    }

    private void LogUnhandledException()
    {
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionFeature is not null)
        {
            _logger.LogError(exceptionFeature.Error, "Unhandled exception at {Path}", exceptionFeature.Path);
        }
    }
}
