namespace CourseShare.Services.ViewModels._UserViewModels;

public class ChangeUserRole
{
    public Guid UserId { get; set; }
    public string Role { get; set; } = string.Empty;
}
