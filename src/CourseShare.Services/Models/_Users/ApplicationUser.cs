using Microsoft.AspNetCore.Identity;

namespace CourseShare.Services.Models._Users;

public class ApplicationUser : IdentityUser<Guid>
{
    public static readonly DateTimeOffset PermanentLockoutEnd = DateTimeOffset.MaxValue;

    public string FullName { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
    public string? Bio { get; set; }
    public DateTime CreatedDate { get; set; }

    public bool IsPermanentlyLocked
    {
        get
        {
            return IsPermanentLockout(LockoutEnd);
        }
    }

    public static bool IsPermanentLockout(DateTimeOffset? lockoutEnd)
    {
        return lockoutEnd.HasValue && lockoutEnd.Value.Year == PermanentLockoutEnd.Year;
    }
}
