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
    public IActionResult Index()
    {
        return View(_userService.GetListFilter());
    }

    [HttpGet("getlist")]
    public async Task<IActionResult> GetList(GetListUser query)
    {
        var result = await _userService.GetListAsync(query, CurrentUserId);
        return PartialOrError(result, "_ListUser");
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateUser model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _userService.CreateAsync(model, CurrentUserId);
        return ToApiResponse(result, StatusCodes.Status201Created);
    }

    [HttpPost("changerole")]
    public async Task<IActionResult> ChangeRole([FromBody] ChangeUserRole model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _userService.ChangeRoleAsync(model, CurrentUserId);
        return ToApiResponse(result);
    }

    [HttpPost("lock")]
    public async Task<IActionResult> Lock([FromBody] LockUser model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _userService.LockAsync(model, CurrentUserId);
        return ToApiResponse(result);
    }

    [HttpPost("unlock")]
    public async Task<IActionResult> Unlock([FromBody] UnlockUser model)
    {
        if (!ModelState.IsValid)
        {
            return InvalidModelResponse();
        }

        var result = await _userService.UnlockAsync(model, CurrentUserId);
        return ToApiResponse(result);
    }
}
