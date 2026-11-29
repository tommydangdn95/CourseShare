using CourseShare.App.Infrastructure.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[Route("account")]
public sealed class AccountController : Controller
{
    [HttpGet("register")]
    [AllowAnonymous]
    public IActionResult Register(string? returnUrl = null) => ViewUnlessSignedIn(returnUrl);

    [HttpGet("login")]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null) => ViewUnlessSignedIn(returnUrl);

    [HttpGet("profile")]
    [Authorize]
    public IActionResult Profile() => View();

    [HttpGet("change-password")]
    [Authorize]
    public IActionResult ChangePassword() => View();

    [HttpGet("access-denied")]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    private IActionResult ViewUnlessSignedIn(string? returnUrl) =>
        User.Identity?.IsAuthenticated == true ? LocalRedirect(Url.LocalUrlOrHome(returnUrl)) : View();
}
