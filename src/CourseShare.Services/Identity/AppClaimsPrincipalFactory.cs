using System.Security.Claims;
using CourseShare.Services.Models._Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CourseShare.Services.Identity;

public sealed class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole<Guid>>
{
    public const string FullNameClaimType = "courseshare:full_name";
    public const string AvatarPathClaimType = "courseshare:avatar_path";

    public AppClaimsPrincipalFactory(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager,
        IOptions<IdentityOptions> options) : base(userManager, roleManager, options)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(FullNameClaimType, user.FullName));

        if (!string.IsNullOrEmpty(user.AvatarPath))
        {
            identity.AddClaim(new Claim(AvatarPathClaimType, user.AvatarPath));
        }

        return identity;
    }
}
