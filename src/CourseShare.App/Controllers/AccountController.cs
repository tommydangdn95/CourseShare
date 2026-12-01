using CourseShare.Services.Applications;
using CourseShare.Services.ViewModels._AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[Route("[controller]")]
public sealed class AccountController : BaseController
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [AllowAnonymous]
    [HttpGet("login")]
    public IActionResult Login(string? returnUrl = null) =>
        User.Identity?.IsAuthenticated == true ? LocalRedirect(LocalUrlOrHome(returnUrl)) : View(new Login { ReturnUrl = returnUrl });

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(Login model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _accountService.LoginAsync(model, cancellationToken);
        return ToApiResponse(result, () => new { RedirectUrl = LocalUrlOrHome(model.ReturnUrl) });
    }

    [AllowAnonymous]
    [HttpGet("register")]
    public IActionResult Register(string? returnUrl = null) =>
        User.Identity?.IsAuthenticated == true ? LocalRedirect(LocalUrlOrHome(returnUrl)) : View(new Register { ReturnUrl = returnUrl });

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(Register model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _accountService.RegisterAsync(model, cancellationToken);
        return ToApiResponse(result, () => new { RedirectUrl = LocalUrlOrHome(model.ReturnUrl) }, StatusCodes.Status201Created);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _accountService.LogoutAsync();
        return DataResponse("Đã đăng xuất.", new { RedirectUrl = "/" });
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken) =>
        ViewOrError(await _accountService.GetProfileAsync(CurrentUserId, cancellationToken));

    [Authorize]
    [HttpPost("profile")]
    public async Task<IActionResult> Profile(UpdateProfile model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _accountService.UpdateProfileAsync(model, CurrentUserId, cancellationToken);
        return ToApiResponse(result, () => new { RedirectUrl = "/account/profile" });
    }

    [Authorize]
    [HttpGet("changepassword")]
    public IActionResult ChangePassword() => View(new ChangePassword());

    [Authorize]
    [HttpPost("changepassword")]
    public async Task<IActionResult> ChangePassword(ChangePassword model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _accountService.ChangePasswordAsync(model, CurrentUserId, cancellationToken);
        return ToApiResponse(result);
    }

    [AllowAnonymous]
    [HttpGet("accessdenied")]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }
}
