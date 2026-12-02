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
        var fullNameClaim = new Claim(FullNameClaimType, user.FullName);
        identity.AddClaim(fullNameClaim);

        if (!string.IsNullOrEmpty(user.AvatarPath))
        {
            var avatarPathClaim = new Claim(AvatarPathClaimType, user.AvatarPath);
            identity.AddClaim(avatarPathClaim);
        }

        return identity;
    }
}
