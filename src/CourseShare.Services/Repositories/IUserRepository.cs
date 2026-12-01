using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._User;
using CourseShare.Services.Models._Users;
using CourseShare.Services.Models.Criterias;
using Microsoft.AspNetCore.Identity;

namespace CourseShare.Services.Repositories;

public interface IUserRepository
{
    Task<IdentityResult> CreateAsync(ApplicationUser user, string password, string role);
    Task<IdentityResult> UpdateAsync(ApplicationUser user);
    Task<ApplicationUser?> FindByIdAsync(Guid userId);
    Task<ApplicationUser?> FindByEmailAsync(string email);
    Task<bool> CheckPasswordAsync(ApplicationUser user, string password);
    Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string currentPassword, string newPassword);
    Task<string?> GetRoleAsync(ApplicationUser user);
    Task<IdentityResult> ChangeRoleAsync(ApplicationUser user, string role);
    Task<IdentityResult> LockAsync(ApplicationUser user);
    Task<IdentityResult> UnlockAsync(ApplicationUser user);
    Task<PagedResult<UserItem>> GetListAsync(GetListUserCriteria criteria, CancellationToken cancellationToken);
    Task<List<UserItem>> GetListByRolesAsync(IReadOnlyCollection<string> roles, CancellationToken cancellationToken);
    Task<UserItem?> GetInRolesAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken);
    Task<int> CountAsync(CancellationToken cancellationToken);
    Task<int> CountByRoleAsync(string role, CancellationToken cancellationToken);
}
