using CourseShare.Service.Common;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Infrastructure.Http;

public static class InvalidModelStateResponse
{
    public static IActionResult Create(ActionContext context) =>
        new BadRequestObjectResult(new ApiResponse(
            false,
            ResultMessages.ValidationFailed,
            Errors: FieldErrorFormatter.Format(context.ModelState)));
}
