using CourseShare.Domain.Common;
using CourseShare.Domain.Entities;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Accounts;
using CourseShare.Service.Identity;
using CourseShare.Service.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CourseShare.App.Infrastructure.Identity;

public sealed class AccountService : IAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ICurrentUser _currentUser;
    private readonly IFileStorageService _fileStorage;
    private readonly ILogger<AccountService> _logger;

    public AccountService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,
        ICurrentUser currentUser, IFileStorageService fileStorage, ILogger<AccountService> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _currentUser = currentUser;
        _fileStorage = fileStorage;
        _logger = logger;
    }

    public async Task<Result> RegisterAsync(RegisterAccountCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = new ApplicationUser
        {
            UserName = command.Email,
            Email = command.Email,
            FullName = command.FullName
        };

        var creationResult = await _userManager.CreateAsync(user, command.Password);
        if (!creationResult.Succeeded)
        {
            return Result.InvalidFields(
                IdentityErrorFieldMapper.ToFieldErrors(creationResult.Errors, nameof(RegisterAccountCommand.Password)));
        }

        await _userManager.AddToRoleAsync(user, Roles.Student);
        await _signInManager.SignInAsync(user, isPersistent: false);
        _logger.LogInformation("User {UserId} registered.", user.Id);

        return Result.Success(AccountMessages.RegistrationSucceeded);
    }

    public async Task<Result> SignInAsync(SignInCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByEmailAsync(command.Email);
        if (user is null)
        {
            return Result.Invalid(AccountMessages.InvalidCredentials);
        }

        if (user.IsPermanentlyLocked)
        {
            return Result.Invalid(AccountMessages.AccountLocked);
        }

        var signInResult = await _signInManager.PasswordSignInAsync(user, command.Password, command.RememberMe,
            lockoutOnFailure: true);

        if (signInResult.IsLockedOut)
        {
            return Result.Invalid(AccountMessages.TooManyFailedAttempts);
        }

        if (!signInResult.Succeeded)
        {
            return Result.Invalid(AccountMessages.InvalidCredentials);
        }

        _logger.LogInformation("User {UserId} signed in.", user.Id);
        return Result.Success();
    }

    public Task SignOutAsync() => _signInManager.SignOutAsync();

    public async Task<Result<ProfileModel>> GetProfileAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await FindCurrentUserAsync();
        return user is null
            ? Result<ProfileModel>.From(Result.NotFound(AccountMessages.AccountNotFound))
            : Result<ProfileModel>.Success(await ToProfileAsync(user));
    }

    public async Task<Result<ProfileModel>> UpdateProfileAsync(ProfileInput input, CancellationToken cancellationToken)
    {
        var user = await FindCurrentUserAsync();
        if (user is null)
        {
            return Result<ProfileModel>.From(Result.NotFound(AccountMessages.AccountNotFound));
        }

        if (input.Avatar is not null)
        {
            var avatarResult = await _fileStorage.SaveImageAsync(input.Avatar, nameof(ProfileInput.Avatar), cancellationToken);
            if (!avatarResult.Succeeded)
            {
                return Result<ProfileModel>.From(avatarResult);
            }

            user.AvatarPath = avatarResult.Value!.RelativePath;
        }

        user.FullName = input.FullName.Trim();
        user.Bio = string.IsNullOrWhiteSpace(input.Bio) ? null : input.Bio.Trim();

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return Result<ProfileModel>.From(Result.Invalid(AccountMessages.ProfileUpdateFailed));
        }

        await _signInManager.RefreshSignInAsync(user);
        return Result<ProfileModel>.Success(await ToProfileAsync(user), AccountMessages.ProfileUpdated);
    }

    public async Task<Result> ChangePasswordAsync(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await FindCurrentUserAsync();
        if (user is null)
        {
            return Result.NotFound(AccountMessages.AccountNotFound);
        }

        var changeResult = await _userManager.ChangePasswordAsync(user, command.CurrentPassword, command.NewPassword);
        if (!changeResult.Succeeded)
        {
            return Result.InvalidFields(
                IdentityErrorFieldMapper.ToFieldErrors(changeResult.Errors, nameof(ChangePasswordCommand.NewPassword)));
        }

        await _signInManager.RefreshSignInAsync(user);
        return Result.Success(AccountMessages.PasswordChanged);
    }

    private async Task<ApplicationUser?> FindCurrentUserAsync() =>
        _currentUser.UserId is null ? null : await _userManager.FindByIdAsync(_currentUser.UserId);

    private async Task<ProfileModel> ToProfileAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        return new ProfileModel(
            user.FullName,
            user.Email ?? string.Empty,
            user.Bio,
            MediaUrls.ForImage(user.AvatarPath),
            roles.FirstOrDefault() ?? string.Empty);
    }
}
