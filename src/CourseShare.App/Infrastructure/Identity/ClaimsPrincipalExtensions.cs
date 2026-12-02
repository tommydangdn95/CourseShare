using System.Security.Claims;
using CourseShare.Services.Identity;
using CourseShare.Services.Utils;

namespace CourseShare.App.Infrastructure.Identity;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal user)
    {
        return Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ? userId : null;
    }

    public static string GetFullName(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(AppClaimsPrincipalFactory.FullNameClaimType) ?? user.Identity?.Name ?? string.Empty;
    }

    public static string? GetAvatarUrl(this ClaimsPrincipal user)
    {
        var userId = user.GetUserId();
        return userId.HasValue ? MediaUrls.ForAvatar(userId.Value, user.FindFirstValue(AppClaimsPrincipalFactory.AvatarPathClaimType)) : null;
    }
}
