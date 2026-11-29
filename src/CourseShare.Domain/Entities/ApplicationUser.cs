using Microsoft.AspNetCore.Identity;

namespace CourseShare.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public static readonly DateTimeOffset PermanentLockoutEnd = DateTimeOffset.MaxValue;

    public string FullName { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
    public string? Bio { get; set; }
    public DateTime CreatedAt { get; set; }

    public bool IsPermanentlyLocked =>
        LockoutEnd.HasValue && LockoutEnd.Value.Year == PermanentLockoutEnd.Year;
}
