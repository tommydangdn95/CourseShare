using CourseShare.App.Infrastructure.Http;
using CourseShare.App.ViewModels.Account;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Api;

[Route("api/account")]
public sealed class AccountApiController : ApiControllerBase
{
    private const string HomeUrl = "/";

    private readonly IAccountService _accountService;

    public AccountApiController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await _accountService.RegisterAsync(request.ToCommand(), cancellationToken);
        return RedirectResponseTo(request.ReturnUrl, result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _accountService.SignInAsync(request.ToCommand(), cancellationToken);
        return RedirectResponseTo(request.ReturnUrl, result);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _accountService.SignOutAsync();
        return SuccessResponse(new RedirectResponse(HomeUrl));
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken) =>
        (await _accountService.GetProfileAsync(cancellationToken)).ToApiResult();

    [HttpPut("profile")]
    [Authorize]
    [RequestSizeLimit(UploadLimits.ImageRequestBytes)]
    public async Task<IActionResult> UpdateProfile([FromForm] ProfileRequest request, CancellationToken cancellationToken) =>
        (await _accountService.UpdateProfileAsync(request.ToInput(), cancellationToken)).ToApiResult();

    [HttpPut("password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken) =>
        (await _accountService.ChangePasswordAsync(request.ToCommand(), cancellationToken)).ToApiResult();
}
