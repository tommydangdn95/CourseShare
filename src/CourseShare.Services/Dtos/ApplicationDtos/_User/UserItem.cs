namespace CourseShare.Services.Dtos.ApplicationDtos._User;

public sealed class UserItem
{
    public Guid UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public DateTimeOffset? LockoutEnd { get; init; }
    public string? AvatarPath { get; init; }
    public string? Bio { get; init; }
    public DateTime CreatedDate { get; init; }
}
