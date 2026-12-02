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
    protected const string HomeUrl = "/";

    protected Guid CurrentUserId
    {
        get
        {
            var userId = CurrentUserIdOrNull;
            if (!userId.HasValue)
            {
                throw new UnauthorizedAccessException();
            }

            return userId.Value;
        }
    }

    protected Guid? CurrentUserIdOrNull
    {
        get
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userIdClaim, out var userId))
            {
                return userId;
            }

            return null;
        }
    }

    protected bool IsAdmin
    {
        get
        {
            return User.IsInRole(RoleConst.Admin);
        }
    }

    protected bool IsStudent
    {
        get
        {
            return User.IsInRole(RoleConst.Student);
        }
    }

    protected IActionResult ToApiResponse(IResult result, int successStatusCode = StatusCodes.Status200OK)
    {
        if (!result.IsSuccess)
        {
            return ErrorResponse(result);
        }

        var response = new ApiCommandResponse
        {
            IsSuccess = true,
            Message = result.Message,
            StatusCode = successStatusCode
        };
        return StatusCode(successStatusCode, response);
    }

    protected IActionResult ToApiResponse<TData>(IResultData<TData> result, int successStatusCode = StatusCodes.Status200OK)
    {
        if (!result.IsSuccess)
        {
            return ErrorResponse(result);
        }

        return DataResponse(result.Message, result.Data, successStatusCode);
    }

    protected IActionResult ToApiResponse<TData>(IResult result, TData data, int successStatusCode = StatusCodes.Status200OK)
    {
        if (!result.IsSuccess)
        {
            return ErrorResponse(result);
        }

        return DataResponse(result.Message, data, successStatusCode);
    }

    protected IActionResult DataResponse<TData>(string message, TData data, int statusCode = StatusCodes.Status200OK)
    {
        var response = new ApiCommandDataResponse<TData>
        {
            IsSuccess = true,
            Message = message,
            StatusCode = statusCode,
            Data = data
        };
        return StatusCode(statusCode, response);
    }

    protected IActionResult InvalidModelResponse()
    {
        var errors = new Dictionary<string, string>();
        foreach (var entry in ModelState)
        {
            if (entry.Value.Errors.Count > 0)
            {
                errors[entry.Key] = FirstMessageOf(entry.Value.Errors);
            }
        }

        var result = Result.InvalidFields(errors);
        return ErrorResponse(result);
    }

    protected IActionResult ErrorResponse(IResult result)
    {
        var statusCode = StatusCodeFor(result.ErrorType);
        var response = new ApiErrorResponse
        {
            IsSuccess = false,
            Message = result.Message,
            StatusCode = statusCode,
            Errors = result.Errors.Count == 0 ? null : result.Errors
        };
        return StatusCode(statusCode, response);
    }

    protected IActionResult PartialOrError<TModel>(IResultData<TModel> result, string partialViewName)
    {
        if (!result.IsSuccess)
        {
            return ErrorResponse(result);
        }

        return PartialView(partialViewName, result.Data);
    }

    protected IActionResult ViewOrError<TModel>(IResultData<TModel> result, string? viewName = null)
    {
        if (!result.IsSuccess)
        {
            var statusCode = StatusCodeFor(result.ErrorType);
            return StatusCode(statusCode);
        }

        return View(viewName, result.Data);
    }

    protected string LocalUrlOrHome(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return returnUrl;
        }

        return HomeUrl;
    }

    private static string FirstMessageOf(ModelErrorCollection errors)
    {
        foreach (var error in errors)
        {
            if (!string.IsNullOrEmpty(error.ErrorMessage))
            {
                return error.ErrorMessage;
            }
        }

        return Result.InvalidDataMessage;
    }

    private static int StatusCodeFor(ResultErrorType errorType)
    {
        switch (errorType)
        {
            case ResultErrorType.None:
                return StatusCodes.Status200OK;
            case ResultErrorType.NotFound:
                return StatusCodes.Status404NotFound;
            case ResultErrorType.Forbidden:
                return StatusCodes.Status403Forbidden;
            case ResultErrorType.Conflict:
                return StatusCodes.Status409Conflict;
            default:
                return StatusCodes.Status400BadRequest;
        }
    }
}
