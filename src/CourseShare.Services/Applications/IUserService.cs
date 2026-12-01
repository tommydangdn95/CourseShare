using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels._UserViewModels;

namespace CourseShare.Services.Applications;

public interface IUserService
{
    UserListFilter GetListFilter();
    Task<IResultData<UserList>> GetListAsync(GetListUser query, Guid currentUserId, CancellationToken cancellationToken);
    Task<IResultData<Guid>> CreateAsync(CreateUser model, Guid currentUserId, CancellationToken cancellationToken);
    Task<IResult> ChangeRoleAsync(ChangeUserRole model, Guid currentUserId, CancellationToken cancellationToken);
    Task<IResult> LockAsync(LockUser model, Guid currentUserId, CancellationToken cancellationToken);
    Task<IResult> UnlockAsync(UnlockUser model, Guid currentUserId, CancellationToken cancellationToken);
}
