using CourseShare.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CourseShare.Domain.Data.Seed.Seeders;

public sealed class UserSeeder : IDataSeeder
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SeedOptions _options;

    public UserSeeder(UserManager<ApplicationUser> userManager, IOptions<SeedOptions> options)
    {
        _userManager = userManager;
        _options = options.Value;
    }

    public int Order => 2;

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.DefaultPassword))
        {
            throw new InvalidOperationException("Seed:DefaultPassword chưa được cấu hình trong appsettings.Development.json.");
        }

        foreach (var account in SeedAccounts.All)
        {
            var user = await _userManager.FindByEmailAsync(account.Email) ?? await CreateUserAsync(account);

            if (!await _userManager.IsInRoleAsync(user, account.Role))
            {
                await _userManager.AddToRoleAsync(user, account.Role);
            }

            if (account.IsLocked && !user.IsPermanentlyLocked)
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, ApplicationUser.PermanentLockoutEnd);
            }
        }
    }

    private async Task<ApplicationUser> CreateUserAsync(SeedAccount account)
    {
        var user = new ApplicationUser
        {
            UserName = account.Email,
            Email = account.Email,
            EmailConfirmed = true,
            FullName = account.FullName,
            Bio = account.Biography
        };

        var result = await _userManager.CreateAsync(user, _options.DefaultPassword);
        if (!result.Succeeded)
        {
            var errorDescriptions = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Không tạo được tài khoản seed {account.Email}: {errorDescriptions}");
        }

        return user;
    }
}
