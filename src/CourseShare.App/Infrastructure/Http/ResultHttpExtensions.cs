using CourseShare.Service.Common;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Infrastructure.Http;

public static class ResultHttpExtensions
{
    public static int ToStatusCode(this ServiceError error) => error switch
    {
        ServiceError.None => StatusCodes.Status200OK,
        ServiceError.NotFound => StatusCodes.Status404NotFound,
        ServiceError.Forbidden => StatusCodes.Status403Forbidden,
        ServiceError.Validation => StatusCodes.Status400BadRequest,
        ServiceError.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status500InternalServerError
    };

    public static IActionResult ToApiResult(this Result result, object? data = null)
    {
        var response = new ApiResponse(
            result.Succeeded,
            result.Message,
            data,
            FieldErrorFormatter.Format(result.FieldErrors));

        return new ObjectResult(response) { StatusCode = result.Error.ToStatusCode() };
    }

    public static IActionResult ToApiResult<TValue>(this Result<TValue> result) =>
        ((Result)result).ToApiResult(result.Value);

    public static IActionResult? ToErrorPage(this Result result) => result.Error switch
    {
        ServiceError.None => null,
        ServiceError.NotFound => new NotFoundResult(),
        ServiceError.Forbidden => new ForbidResult(),
        _ => new BadRequestResult()
    };
}
