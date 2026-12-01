using CourseShare.Services.Models._Users;
using Microsoft.AspNetCore.Identity;

namespace CourseShare.Services.Repositories;

public interface IAccountRepository
{
    Task<SignInResult> PasswordSignInAsync(ApplicationUser user, string password, bool rememberMe);
    Task SignInAsync(ApplicationUser user, bool isPersistent);
    Task SignOutAsync();
    Task RefreshSignInAsync(ApplicationUser user);
}
