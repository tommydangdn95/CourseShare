using CourseShare.App.ViewModels.Fragments;
using CourseShare.App.ViewModels.Users;
using CourseShare.Domain.Common;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Controllers.Fragments;

[Authorize(Roles = Roles.Admin)]
[Route("fragments/admin")]
public sealed class AdminFragmentsController : FragmentControllerBase
{
    private readonly IDashboardService _dashboardService;
    private readonly ICategoryService _categoryService;
    private readonly IUserManagementService _userService;

    public AdminFragmentsController(IDashboardService dashboardService, ICategoryService categoryService,
        IUserManagementService userService)
    {
        _dashboardService = dashboardService;
        _categoryService = categoryService;
        _userService = userService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Fragment("Admin/_Dashboard", await _dashboardService.GetSummaryAsync(cancellationToken));

    [HttpGet("categories")]
    public async Task<IActionResult> Categories([FromQuery(Name = "q")] string? search, CancellationToken cancellationToken) =>
        Fragment("Admin/_CategoryTable", new CategoryTableViewModel(await _categoryService.GetCategoriesAsync(search, cancellationToken)));

    [HttpGet("users")]
    public async Task<IActionResult> Users([FromQuery] UserSearchRequest request, CancellationToken cancellationToken) =>
        Fragment("Admin/_UserTable", new UserTableViewModel(await _userService.GetUsersAsync(request.ToQuery(), cancellationToken)));
}
