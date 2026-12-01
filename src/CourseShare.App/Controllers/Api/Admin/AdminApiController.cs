using CourseShare.App.Infrastructure.Http;
using CourseShare.App.ViewModels.Categories;
using CourseShare.App.ViewModels.Users;
using CourseShare.Domain.Common;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Api.Admin;

[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public sealed class AdminApiController : ApiControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IUserManagementService _userService;

    public AdminApiController(ICategoryService categoryService, IUserManagementService userService)
    {
        _categoryService = categoryService;
        _userService = userService;
    }

    [HttpGet("categories/{categoryId:int}")]
    public async Task<IActionResult> GetCategory(int categoryId, CancellationToken cancellationToken) =>
        (await _categoryService.GetCategoryAsync(categoryId, cancellationToken)).ToApiResult();

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory(CategoryRequest request, CancellationToken cancellationToken) =>
        (await _categoryService.CreateAsync(request.ToInput(), cancellationToken)).ToApiResult();

    [HttpPut("categories/{categoryId:int}")]
    public async Task<IActionResult> UpdateCategory(int categoryId, CategoryRequest request, CancellationToken cancellationToken) =>
        (await _categoryService.UpdateAsync(categoryId, request.ToInput(), cancellationToken)).ToApiResult();

    [HttpDelete("categories/{categoryId:int}")]
    public async Task<IActionResult> DeleteCategory(int categoryId, CancellationToken cancellationToken) =>
        (await _categoryService.DeleteAsync(categoryId, cancellationToken)).ToApiResult();

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser(CreateUserRequest request, CancellationToken cancellationToken) =>
        (await _userService.CreateAsync(request.ToCommand(), cancellationToken)).ToApiResult();

    [HttpPost("users/{userId}/role")]
    public async Task<IActionResult> ChangeRole(string userId, ChangeRoleRequest request, CancellationToken cancellationToken) =>
        (await _userService.ChangeRoleAsync(userId, request.Role, cancellationToken)).ToApiResult();

    [HttpPost("users/{userId}/lock")]
    public async Task<IActionResult> LockUser(string userId, CancellationToken cancellationToken) =>
        (await _userService.LockAsync(userId, cancellationToken)).ToApiResult();

    [HttpPost("users/{userId}/unlock")]
    public async Task<IActionResult> UnlockUser(string userId, CancellationToken cancellationToken) =>
        (await _userService.UnlockAsync(userId, cancellationToken)).ToApiResult();
}
