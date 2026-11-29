using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Accounts;

namespace CourseShare.Service.Interfaces;

public interface IAccountService
{
    Task<Result> RegisterAsync(RegisterAccountCommand command, CancellationToken cancellationToken);

    Task<Result> SignInAsync(SignInCommand command, CancellationToken cancellationToken);

    Task SignOutAsync();

    Task<Result<ProfileModel>> GetProfileAsync(CancellationToken cancellationToken);

    Task<Result<ProfileModel>> UpdateProfileAsync(ProfileInput input, CancellationToken cancellationToken);

    Task<Result> ChangePasswordAsync(ChangePasswordCommand command, CancellationToken cancellationToken);
}
