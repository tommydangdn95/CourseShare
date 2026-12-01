using CourseShare.Services.Models._Users;
using Microsoft.AspNetCore.Identity;

namespace CourseShare.Services.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountRepository(SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }

    public Task<SignInResult> PasswordSignInAsync(ApplicationUser user, string password, bool rememberMe) =>
        _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: true);

    public Task SignInAsync(ApplicationUser user, bool isPersistent) => _signInManager.SignInAsync(user, isPersistent);

    public Task SignOutAsync() => _signInManager.SignOutAsync();

    public Task RefreshSignInAsync(ApplicationUser user) => _signInManager.RefreshSignInAsync(user);
}
