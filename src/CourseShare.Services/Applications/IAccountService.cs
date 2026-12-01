using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels._AccountViewModels;

namespace CourseShare.Services.Applications;

public interface IAccountService
{
    Task<IResult> LoginAsync(Login model, CancellationToken cancellationToken);
    Task<IResult> RegisterAsync(Register model, CancellationToken cancellationToken);
    Task LogoutAsync();
    Task<IResultData<UpdateProfile>> GetProfileAsync(Guid userId, CancellationToken cancellationToken);
    Task<IResult> UpdateProfileAsync(UpdateProfile model, Guid userId, CancellationToken cancellationToken);
    Task<IResult> ChangePasswordAsync(ChangePassword model, Guid userId, CancellationToken cancellationToken);
}
