using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Users;

namespace CourseShare.Service.Interfaces;

public interface IUserManagementService
{
    Task<PagedResult<UserListItem>> GetUsersAsync(UserQuery query, CancellationToken cancellationToken);

    Task<Result<UserListItem>> CreateAsync(CreateUserCommand command, CancellationToken cancellationToken);

    Task<Result<UserListItem>> ChangeRoleAsync(string userId, string role, CancellationToken cancellationToken);

    Task<Result<UserListItem>> LockAsync(string userId, CancellationToken cancellationToken);

    Task<Result<UserListItem>> UnlockAsync(string userId, CancellationToken cancellationToken);
}
