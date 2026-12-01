using CourseShare.App.Infrastructure.Http;
using CourseShare.Service.Common;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Fragments;

public abstract class FragmentControllerBase : Controller
{
    private const string FragmentViewFolder = "~/Views/Fragments/";

    protected PartialViewResult Fragment(string viewName, object model) =>
        PartialView($"{FragmentViewFolder}{viewName}.cshtml", model);

    protected IActionResult FragmentOrError<TValue>(Result<TValue> result, string viewName, Func<TValue, object> toModel) =>
        result.Succeeded ? Fragment(viewName, toModel(result.Value!)) : StatusCode(result.Error.ToStatusCode());
}
