using System.Security.Claims;
using CourseShare.Services.Consts;
using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.Apis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using IResult = CourseShare.Services.Dtos.IResult;

namespace CourseShare.App.Controllers;

public abstract class BaseController : Controller
{
    protected Guid CurrentUserId =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? userId
            : throw new UnauthorizedAccessException();

    protected Guid? CurrentUserIdOrNull =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ? userId : null;

    protected bool IsAdmin => User.IsInRole(RoleConst.Admin);

    protected bool IsStudent => User.IsInRole(RoleConst.Student);

    protected IActionResult ToApiResponse(IResult result, int successStatusCode = StatusCodes.Status200OK)
    {
        if (!result.IsSuccess)
        {
            return ErrorResponse(result);
        }

        return StatusCode(successStatusCode, new ApiCommandResponse
        {
            IsSuccess = true,
            Message = result.Message,
            StatusCode = successStatusCode
        });
    }

    protected IActionResult ToApiResponse<TData>(IResultData<TData> result, int successStatusCode = StatusCodes.Status200OK) =>
        result.IsSuccess ? DataResponse(result.Message, result.Data, successStatusCode) : ErrorResponse(result);

    protected IActionResult ToApiResponse<TData>(IResult result, Func<TData> dataFactory,
        int successStatusCode = StatusCodes.Status200OK) =>
        result.IsSuccess ? DataResponse(result.Message, dataFactory(), successStatusCode) : ErrorResponse(result);

    protected IActionResult DataResponse<TData>(string message, TData data, int statusCode = StatusCodes.Status200OK) =>
        StatusCode(statusCode, new ApiCommandDataResponse<TData>
        {
            IsSuccess = true,
            Message = message,
            StatusCode = statusCode,
            Data = data
        });

    protected IActionResult InvalidModelResponse()
    {
        var errors = ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .ToDictionary(entry => entry.Key, entry => FirstMessageOf(entry.Value!.Errors));

        return ErrorResponse(Result.InvalidFields(errors));
    }

    protected IActionResult ErrorResponse(IResult result)
    {
        var statusCode = StatusCodeFor(result.ErrorType);
        return StatusCode(statusCode, new ApiErrorResponse
        {
            IsSuccess = false,
            Message = result.Message,
            StatusCode = statusCode,
            Errors = result.Errors.Count == 0 ? null : result.Errors
        });
    }

    protected IActionResult PartialOrError<TModel>(IResultData<TModel> result, string partialViewName) =>
        result.IsSuccess ? PartialView(partialViewName, result.Data) : ErrorResponse(result);

    protected IActionResult ViewOrError<TModel>(IResultData<TModel> result, string? viewName = null) =>
        result.IsSuccess ? View(viewName, result.Data) : StatusCode(StatusCodeFor(result.ErrorType));

    protected string LocalUrlOrHome(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/";

    private static string FirstMessageOf(ModelErrorCollection errors) =>
        errors.Select(error => error.ErrorMessage).FirstOrDefault(message => !string.IsNullOrEmpty(message))
            ?? Result.InvalidDataMessage;

    private static int StatusCodeFor(ResultErrorType errorType) => errorType switch
    {
        ResultErrorType.None => StatusCodes.Status200OK,
        ResultErrorType.NotFound => StatusCodes.Status404NotFound,
        ResultErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ResultErrorType.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status400BadRequest
    };
}
