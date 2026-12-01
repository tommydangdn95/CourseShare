using CourseShare.Domain.Common;
using CourseShare.Domain.Data;
using CourseShare.Domain.Entities;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Users;
using CourseShare.Service.Identity;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Service.Implementations;

public sealed class UserManagementService : IUserManagementService
{
    private const int PageSize = 20;
    private const string UserNotFoundMessage = "Không tìm thấy người dùng.";

    private static readonly string[] AssignableRoles = { Roles.Student, Roles.Instructor };

    private readonly AppDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentUser _currentUser;

    public UserManagementService(AppDbContext dbContext, UserManager<ApplicationUser> userManager, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<UserListItem>> GetUsersAsync(UserQuery query, CancellationToken cancellationToken)
    {
        var users = FilterUsers(query);
        var page = PagedResult<UserListItem>.NormalizePage(query.Page);
        var totalCount = await users.CountAsync(cancellationToken);

        var rows = await users
            .OrderBy(user => user.FullName)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(user => new UserRow(
                user.Id,
                user.FullName,
                user.Email ?? string.Empty,
                (from userRole in _dbContext.UserRoles
                 join role in _dbContext.Roles on userRole.RoleId equals role.Id
                 where userRole.UserId == user.Id
                 select role.Name).FirstOrDefault() ?? string.Empty,
                user.LockoutEnd,
                user.AvatarPath,
                user.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<UserListItem>(rows.Select(ToListItem).ToList(), totalCount, page, PageSize);
    }

    public async Task<Result<UserListItem>> CreateAsync(CreateUserCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!AssignableRoles.Contains(command.Role))
        {
            return Result<UserListItem>.From(Result.InvalidField(nameof(CreateUserCommand.Role), "Vai trò không hợp lệ."));
        }

        var user = new ApplicationUser
        {
            UserName = command.Email,
            Email = command.Email,
            EmailConfirmed = true,
            FullName = command.FullName
        };

        var creationResult = await _userManager.CreateAsync(user, command.Password);
        if (!creationResult.Succeeded)
        {
            return Result<UserListItem>.From(Result.InvalidFields(
                IdentityErrorFieldMapper.ToFieldErrors(creationResult.Errors, nameof(CreateUserCommand.Password))));
        }

        await _userManager.AddToRoleAsync(user, command.Role);
        return Result<UserListItem>.Success(ToListItem(user, command.Role), "Đã thêm người dùng.");
    }

    public async Task<Result<UserListItem>> ChangeRoleAsync(string userId, string role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!AssignableRoles.Contains(role))
        {
            return Result<UserListItem>.From(Result.Invalid("Chỉ đổi được giữa vai trò Học viên và Giảng viên."));
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result<UserListItem>.From(Result.NotFound(UserNotFoundMessage));
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Contains(Roles.Admin))
        {
            return Result<UserListItem>.From(Result.Forbidden("Không thể đổi vai trò của tài khoản Admin."));
        }

        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, role);
        await _userManager.UpdateSecurityStampAsync(user);

        return Result<UserListItem>.Success(ToListItem(user, role), "Đã đổi vai trò.");
    }

    public async Task<Result<UserListItem>> LockAsync(string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var userResult = await FindChangeableUserAsync(userId, "Không thể khóa chính mình.", "Không thể khóa tài khoản Admin.");
        if (!userResult.Succeeded)
        {
            return Result<UserListItem>.From(userResult);
        }

        var (user, role) = userResult.Value!;
        await _userManager.SetLockoutEnabledAsync(user, true);
        await _userManager.SetLockoutEndDateAsync(user, ApplicationUser.PermanentLockoutEnd);
        await _userManager.UpdateSecurityStampAsync(user);

        return Result<UserListItem>.Success(ToListItem(user, role), "Đã khóa tài khoản.");
    }

    public async Task<Result<UserListItem>> UnlockAsync(string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var userResult = await FindChangeableUserAsync(userId, "Không thể mở khóa chính mình.", "Không thể thay đổi tài khoản Admin.");
        if (!userResult.Succeeded)
        {
            return Result<UserListItem>.From(userResult);
        }

        var (user, role) = userResult.Value!;
        await _userManager.SetLockoutEndDateAsync(user, null);
        await _userManager.ResetAccessFailedCountAsync(user);

        return Result<UserListItem>.Success(ToListItem(user, role), "Đã mở khóa tài khoản.");
    }

    private IQueryable<ApplicationUser> FilterUsers(UserQuery query)
    {
        var users = _dbContext.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim();
            users = users.Where(user => user.FullName.Contains(keyword) || (user.Email != null && user.Email.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(query.Role))
        {
            users = users.Where(user => _dbContext.UserRoles.Any(userRole => userRole.UserId == user.Id &&
                _dbContext.Roles.Any(role => role.Id == userRole.RoleId && role.Name == query.Role)));
        }

        var permanentLockoutEnd = ApplicationUser.PermanentLockoutEnd;
        return query.Status switch
        {
            UserStatusFilter.Locked => users.Where(user => user.LockoutEnd == permanentLockoutEnd),
            UserStatusFilter.Active => users.Where(user => user.LockoutEnd == null || user.LockoutEnd != permanentLockoutEnd),
            _ => users
        };
    }

    private async Task<Result<(ApplicationUser User, string Role)>> FindChangeableUserAsync(string userId,
        string selfMessage, string adminMessage)
    {
        if (userId == _currentUser.UserId)
        {
            return Result<(ApplicationUser, string)>.From(Result.Invalid(selfMessage));
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result<(ApplicationUser, string)>.From(Result.NotFound(UserNotFoundMessage));
        }

        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains(Roles.Admin))
        {
            return Result<(ApplicationUser, string)>.From(Result.Forbidden(adminMessage));
        }

        return Result<(ApplicationUser, string)>.Success((user, roles.FirstOrDefault() ?? string.Empty));
    }

    private UserListItem ToListItem(UserRow row) =>
        new(
            row.Id,
            row.FullName,
            row.Email,
            row.Role,
            row.LockoutEnd.HasValue && row.LockoutEnd.Value.Year == ApplicationUser.PermanentLockoutEnd.Year,
            row.Id == _currentUser.UserId,
            MediaUrls.ForImage(row.AvatarPath),
            row.CreatedAt);

    private UserListItem ToListItem(ApplicationUser user, string role) =>
        ToListItem(new UserRow(user.Id, user.FullName, user.Email ?? string.Empty, role, user.LockoutEnd, user.AvatarPath, user.CreatedAt));

    private sealed record UserRow(
        string Id,
        string FullName,
        string Email,
        string Role,
        DateTimeOffset? LockoutEnd,
        string? AvatarPath,
        DateTime CreatedAt);
}
