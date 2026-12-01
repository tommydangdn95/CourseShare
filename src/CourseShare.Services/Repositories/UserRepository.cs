using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._User;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Models._Users;
using CourseShare.Services.Models.Criterias;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Services.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _dbContext;

    public UserRepository(UserManager<ApplicationUser> userManager, AppDbContext dbContext)
    {
        _userManager = userManager;
        _dbContext = dbContext;
    }

    public async Task<IdentityResult> CreateAsync(ApplicationUser user, string password, string role)
    {
        var creationResult = await _userManager.CreateAsync(user, password);
        if (!creationResult.Succeeded)
        {
            return creationResult;
        }

        return await _userManager.AddToRoleAsync(user, role);
    }

    public Task<IdentityResult> UpdateAsync(ApplicationUser user) => _userManager.UpdateAsync(user);

    public Task<ApplicationUser?> FindByIdAsync(Guid userId) => _userManager.FindByIdAsync(userId.ToString());

    public Task<ApplicationUser?> FindByEmailAsync(string email) => _userManager.FindByEmailAsync(email);

    public Task<bool> CheckPasswordAsync(ApplicationUser user, string password) => _userManager.CheckPasswordAsync(user, password);

    public Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string currentPassword, string newPassword) =>
        _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

    public async Task<string?> GetRoleAsync(ApplicationUser user) =>
        (await _userManager.GetRolesAsync(user)).FirstOrDefault();

    public async Task<IdentityResult> ChangeRoleAsync(ApplicationUser user, string role)
    {
        var currentRoles = await _userManager.GetRolesAsync(user);
        var removalResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
        if (!removalResult.Succeeded)
        {
            return removalResult;
        }

        var additionResult = await _userManager.AddToRoleAsync(user, role);
        if (!additionResult.Succeeded)
        {
            return additionResult;
        }

        return await _userManager.UpdateSecurityStampAsync(user);
    }

    public async Task<IdentityResult> LockAsync(ApplicationUser user)
    {
        var enableResult = await _userManager.SetLockoutEnabledAsync(user, true);
        if (!enableResult.Succeeded)
        {
            return enableResult;
        }

        var lockResult = await _userManager.SetLockoutEndDateAsync(user, ApplicationUser.PermanentLockoutEnd);
        if (!lockResult.Succeeded)
        {
            return lockResult;
        }

        return await _userManager.UpdateSecurityStampAsync(user);
    }

    public async Task<IdentityResult> UnlockAsync(ApplicationUser user)
    {
        var unlockResult = await _userManager.SetLockoutEndDateAsync(user, null);
        if (!unlockResult.Succeeded)
        {
            return unlockResult;
        }

        return await _userManager.ResetAccessFailedCountAsync(user);
    }

    public async Task<PagedResult<UserItem>> GetListAsync(GetListUserCriteria criteria, CancellationToken cancellationToken)
    {
        var query = FilterUsers(criteria);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await SelectItems(query
                .OrderBy(user => user.FullName)
                .ThenBy(user => user.Id)
                .Skip((criteria.Page - 1) * criteria.RowsPerPage)
                .Take(criteria.RowsPerPage))
            .ToListAsync(cancellationToken);

        return new PagedResult<UserItem>(items, totalCount, criteria.Page, criteria.RowsPerPage);
    }

    public Task<List<UserItem>> GetListByRolesAsync(IReadOnlyCollection<string> roles, CancellationToken cancellationToken) =>
        SelectItems(UsersInRoles(roles).OrderBy(user => user.FullName)).ToListAsync(cancellationToken);

    public Task<UserItem?> GetInRolesAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken) =>
        SelectItems(UsersInRoles(roles).Where(user => user.Id == userId)).FirstOrDefaultAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken) => _dbContext.Users.CountAsync(cancellationToken);

    public Task<int> CountByRoleAsync(string role, CancellationToken cancellationToken) =>
        (from userRole in _dbContext.UserRoles
         join identityRole in _dbContext.Roles on userRole.RoleId equals identityRole.Id
         where identityRole.Name == role
         select userRole.UserId)
        .CountAsync(cancellationToken);

    private IQueryable<ApplicationUser> FilterUsers(GetListUserCriteria criteria)
    {
        var query = _dbContext.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(criteria.Keyword))
        {
            var keyword = criteria.Keyword.Trim();
            query = query.Where(user => user.FullName.Contains(keyword) || (user.Email != null && user.Email.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Role))
        {
            query = UsersInRoles(new[] { criteria.Role }, query);
        }

        var permanentLockoutEnd = ApplicationUser.PermanentLockoutEnd;
        if (criteria.Status == UserStatusFilter.Locked)
        {
            query = query.Where(user => user.LockoutEnd == permanentLockoutEnd);
        }

        if (criteria.Status == UserStatusFilter.Active)
        {
            query = query.Where(user => user.LockoutEnd == null || user.LockoutEnd != permanentLockoutEnd);
        }

        return query;
    }

    private IQueryable<ApplicationUser> UsersInRoles(IReadOnlyCollection<string> roles, IQueryable<ApplicationUser>? source = null)
    {
        var users = source ?? _dbContext.Users.AsNoTracking();
        return users.Where(user => _dbContext.UserRoles.Any(userRole => userRole.UserId == user.Id &&
            _dbContext.Roles.Any(identityRole => identityRole.Id == userRole.RoleId && roles.Contains(identityRole.Name!))));
    }

    private IQueryable<UserItem> SelectItems(IQueryable<ApplicationUser> users) =>
        users.Select(user => new UserItem
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = (from userRole in _dbContext.UserRoles
                    join identityRole in _dbContext.Roles on userRole.RoleId equals identityRole.Id
                    where userRole.UserId == user.Id
                    select identityRole.Name).FirstOrDefault() ?? string.Empty,
            LockoutEnd = user.LockoutEnd,
            AvatarPath = user.AvatarPath,
            Bio = user.Bio,
            CreatedDate = user.CreatedDate
        });
}
