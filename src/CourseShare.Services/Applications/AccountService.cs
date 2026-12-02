using CourseShare.Services.Consts;
using CourseShare.Services.Dtos;
using CourseShare.Services.Enums;
using CourseShare.Services.Identity;
using CourseShare.Services.Models._Users;
using CourseShare.Services.Repositories;
using CourseShare.Services.Utils;
using CourseShare.Services.ViewModels._AccountViewModels;

namespace CourseShare.Services.Applications;

public class AccountService : IAccountService
{
    private const string InvalidCredentialsMessage = "Email hoặc mật khẩu không đúng.";
    private const string AccountLockedMessage = "Tài khoản đã bị khóa.";
    private const string TooManyFailedAttemptsMessage = "Bạn đã nhập sai mật khẩu 5 lần. Vui lòng thử lại sau 5 phút.";
    private const string AccountNotFoundMessage = "Không tìm thấy tài khoản.";

    private readonly IAccountRepository _accountRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUploadService _uploadService;

    public AccountService(IAccountRepository accountRepository, IUserRepository userRepository, IUploadService uploadService)
    {
        _accountRepository = accountRepository;
        _userRepository = userRepository;
        _uploadService = uploadService;
    }

    public async Task<IResult> LoginAsync(Login model)
    {
        var user = await _userRepository.FindByEmailAsync(model.Email.Trim());
        if (user is null)
        {
            return Result.Failed(InvalidCredentialsMessage);
        }

        if (user.IsPermanentlyLocked)
        {
            return Result.Failed(AccountLockedMessage);
        }

        var signInResult = await _accountRepository.PasswordSignInAsync(user, model.Password, model.RememberMe);
        if (signInResult.IsLockedOut)
        {
            return Result.Failed(TooManyFailedAttemptsMessage);
        }

        if (!signInResult.Succeeded)
        {
            return Result.Failed(InvalidCredentialsMessage);
        }

        return Result.Success("Đăng nhập thành công.");
    }

    public async Task<IResult> RegisterAsync(Register model)
    {
        var email = model.Email.Trim();
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = model.FullName.Trim(),
            CreatedDate = DateTime.UtcNow
        };

        var creationResult = await _userRepository.CreateAsync(user, model.Password, RoleConst.Student);
        if (!creationResult.Succeeded)
        {
            var fieldErrors = IdentityErrorFieldMapper.ToFieldErrors(creationResult.Errors, nameof(Register.Password));
            return Result.InvalidFields(fieldErrors);
        }

        await _accountRepository.SignInAsync(user, false);
        return Result.Success("Đăng ký thành công. Chào mừng bạn đến với CourseShare.");
    }

    public async Task LogoutAsync()
    {
        await _accountRepository.SignOutAsync();
    }

    public async Task<IResultData<UpdateProfile>> GetProfileAsync(Guid userId)
    {
        var user = await _userRepository.FindByIdAsync(userId);
        if (user is null)
        {
            return ResultData<UpdateProfile>.NotFound(AccountNotFoundMessage);
        }

        var role = await _userRepository.GetRoleAsync(user) ?? string.Empty;
        var profile = new UpdateProfile
        {
            FullName = user.FullName,
            Bio = user.Bio,
            Email = user.Email ?? string.Empty,
            AvatarUrl = MediaUrls.ForAvatar(user.Id, user.AvatarPath),
            RoleLabel = RoleLabelOf(role),
            MaximumImageSizeInMegabytes = _uploadService.MaximumImageSizeInMegabytes
        };
        return ResultData<UpdateProfile>.SuccessData(profile);
    }

    public async Task<IResult> UpdateProfileAsync(UpdateProfile model, Guid userId)
    {
        var user = await _userRepository.FindByIdAsync(userId);
        if (user is null)
        {
            return Result.NotFound(AccountNotFoundMessage);
        }

        if (model.Avatar is not null)
        {
            var avatarResult = await _uploadService.SaveImageAsync(model.Avatar, nameof(UpdateProfile.Avatar));
            if (!avatarResult.IsSuccess)
            {
                return avatarResult;
            }

            user.AvatarPath = avatarResult.Data!.RelativePath;
        }

        user.FullName = model.FullName.Trim();
        user.Bio = model.Bio.TrimToNull();

        var updateResult = await _userRepository.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return Result.Failed("Không lưu được hồ sơ. Vui lòng thử lại.");
        }

        await _accountRepository.RefreshSignInAsync(user);
        return Result.Success("Đã lưu hồ sơ.");
    }

    public async Task<IResult> ChangePasswordAsync(ChangePassword model, Guid userId)
    {
        var user = await _userRepository.FindByIdAsync(userId);
        if (user is null)
        {
            return Result.NotFound(AccountNotFoundMessage);
        }

        var changeResult = await _userRepository.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!changeResult.Succeeded)
        {
            var fieldErrors = IdentityErrorFieldMapper.ToFieldErrors(changeResult.Errors, nameof(ChangePassword.NewPassword));
            return Result.InvalidFields(fieldErrors);
        }

        await _accountRepository.RefreshSignInAsync(user);
        return Result.Success("Đã đổi mật khẩu.");
    }

    public static string RoleLabelOf(string role)
    {
        if (Enum.TryParse<RoleType>(role, out var roleType))
        {
            return EnumHelper.GetDisplayName(roleType);
        }

        return role;
    }
}
