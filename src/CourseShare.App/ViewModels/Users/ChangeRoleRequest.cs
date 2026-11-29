using System.ComponentModel.DataAnnotations;

namespace CourseShare.App.ViewModels.Users;

public sealed class ChangeRoleRequest
{
    [Required(ErrorMessage = "Vui lòng chọn vai trò.")]
    public string Role { get; set; } = string.Empty;
}
