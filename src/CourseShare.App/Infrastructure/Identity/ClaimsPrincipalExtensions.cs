using System.Security.Claims;

namespace CourseShare.App.Infrastructure.Identity;

public static class ClaimsPrincipalExtensions
{
    private const string UnknownInitials = "?";

    public static string GetFullName(this ClaimsPrincipal user) =>
        user.FindFirstValue(AppClaimsPrincipalFactory.FullNameClaimType) ?? user.Identity?.Name ?? string.Empty;

    public static string? GetAvatarPath(this ClaimsPrincipal user) =>
        user.FindFirstValue(AppClaimsPrincipalFactory.AvatarPathClaimType);

    public static string GetInitials(this ClaimsPrincipal user)
    {
        var nameParts = user.GetFullName().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (nameParts.Length == 0)
        {
            return UnknownInitials;
        }

        var firstInitial = char.ToUpperInvariant(nameParts[0][0]);
        if (nameParts.Length == 1)
        {
            return firstInitial.ToString();
        }

        var lastInitial = char.ToUpperInvariant(nameParts[^1][0]);
        return $"{firstInitial}{lastInitial}";
    }
}
