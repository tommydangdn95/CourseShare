using CourseShare.Services.Applications;
using CourseShare.Services.ViewModels._AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers;

[Route("[controller]")]
public sealed class AccountController : BaseController
{
    private const string ProfileUrl = "/account/profile";

    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [AllowAnonymous]
    [HttpGet("login")]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var redirectUrl = LocalUrlOrHome(returnUrl);
            return LocalRedirect(redirectUrl);
        }

        var model = new Login
        {
            ReturnUrl = returnUrl
        };
        return View(model);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(Login model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _accountService.LoginAsync(model);
        var data = new { RedirectUrl = LocalUrlOrHome(model.ReturnUrl) };
        return ToApiResponse(result, data);
    }

    [AllowAnonymous]
    [HttpGet("register")]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var redirectUrl = LocalUrlOrHome(returnUrl);
            return LocalRedirect(redirectUrl);
        }

        var model = new Register
        {
            ReturnUrl = returnUrl
        };
        return View(model);
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(Register model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _accountService.RegisterAsync(model);
        var data = new { RedirectUrl = LocalUrlOrHome(model.ReturnUrl) };
        return ToApiResponse(result, data, StatusCodes.Status201Created);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _accountService.LogoutAsync();
        var data = new { RedirectUrl = HomeUrl };
        return DataResponse("Đã đăng xuất.", data);
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> Profile()
    {
        var result = await _accountService.GetProfileAsync(CurrentUserId);
        return ViewOrError(result);
    }

    [Authorize]
    [HttpPost("profile")]
    public async Task<IActionResult> Profile(UpdateProfile model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _accountService.UpdateProfileAsync(model, CurrentUserId);
        var data = new { RedirectUrl = ProfileUrl };
        return ToApiResponse(result, data);
    }

    [Authorize]
    [HttpGet("changepassword")]
    public IActionResult ChangePassword()
    {
        var model = new ChangePassword();
        return View(model);
    }

    [Authorize]
    [HttpPost("changepassword")]
    public async Task<IActionResult> ChangePassword(ChangePassword model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _accountService.ChangePasswordAsync(model, CurrentUserId);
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
