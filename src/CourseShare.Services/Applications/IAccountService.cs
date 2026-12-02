using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels._AccountViewModels;

namespace CourseShare.Services.Applications;

public interface IAccountService
{
    Task<IResult> LoginAsync(Login model);
    Task<IResult> RegisterAsync(Register model);
    Task LogoutAsync();
    Task<IResultData<UpdateProfile>> GetProfileAsync(Guid userId);
    Task<IResult> UpdateProfileAsync(UpdateProfile model, Guid userId);
    Task<IResult> ChangePasswordAsync(ChangePassword model, Guid userId);
}
