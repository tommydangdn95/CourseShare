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
    private readonly IDashboardService _dashboardService;
    private readonly ICategoryService _categoryService;
    private readonly IUserManagementService _userService;

    public AdminApiController(IDashboardService dashboardService, ICategoryService categoryService,
        IUserManagementService userService)
    {
        _dashboardService = dashboardService;
        _categoryService = categoryService;
        _userService = userService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken) =>
        SuccessResponse(await _dashboardService.GetSummaryAsync(cancellationToken));

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories([FromQuery(Name = "q")] string? search, CancellationToken cancellationToken) =>
        SuccessResponse(await _categoryService.GetCategoriesAsync(search, cancellationToken));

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

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] UserSearchRequest request, CancellationToken cancellationToken) =>
        SuccessResponse(await _userService.GetUsersAsync(request.ToQuery(), cancellationToken));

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
