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

    public Task<SignInResult> PasswordSignInAsync(ApplicationUser user, string password, bool rememberMe)
    {
        return _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: true);
    }

    public Task SignInAsync(ApplicationUser user, bool isPersistent)
    {
        return _signInManager.SignInAsync(user, isPersistent);
    }

    public Task SignOutAsync()
    {
        return _signInManager.SignOutAsync();
    }

    public Task RefreshSignInAsync(ApplicationUser user)
    {
        return _signInManager.RefreshSignInAsync(user);
    }
}
