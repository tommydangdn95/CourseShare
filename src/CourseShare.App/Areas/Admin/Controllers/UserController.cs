using CourseShare.App.Controllers;
using CourseShare.Services.Applications;
using CourseShare.Services.Consts;
using CourseShare.Services.ViewModels._UserViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleConst.Admin)]
[Route("admin/[controller]")]
public sealed class UserController : BaseController
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("")]
    public IActionResult Index() => View(_userService.GetListFilter());

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListUser query, CancellationToken cancellationToken) =>
        PartialOrError(await _userService.GetListAsync(query, CurrentUserId, cancellationToken), "_ListUser");

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateUser model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _userService.CreateAsync(model, CurrentUserId, cancellationToken);
        return ToApiResponse(result, StatusCodes.Status201Created);
    }

    [HttpPost("changerole")]
    public async Task<IActionResult> ChangeRole([FromBody] ChangeUserRole model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _userService.ChangeRoleAsync(model, CurrentUserId, cancellationToken));
    }

    [HttpPost("lock")]
    public async Task<IActionResult> Lock([FromBody] LockUser model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _userService.LockAsync(model, CurrentUserId, cancellationToken));
    }

    [HttpPost("unlock")]
    public async Task<IActionResult> Unlock([FromBody] UnlockUser model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        return ToApiResponse(await _userService.UnlockAsync(model, CurrentUserId, cancellationToken));
    }
}
