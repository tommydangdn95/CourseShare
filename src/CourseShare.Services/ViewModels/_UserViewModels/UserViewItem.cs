using CourseShare.Services.Consts;

namespace CourseShare.Services.ViewModels._UserViewModels;

public class UserViewItem
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string RoleLabel { get; set; } = string.Empty;
    public bool IsLocked { get; set; }
    public bool IsCurrentUser { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime CreatedDate { get; set; }

    public bool IsAdmin
    {
        get
        {
            return Role == RoleConst.Admin;
        }
    }

    public bool CanChange
    {
        get
        {
            return !IsAdmin && !IsCurrentUser;
        }
    }
}
