using System.ComponentModel.DataAnnotations;

namespace CourseShare.Services.ViewModels._AccountViewModels;

public class ChangePassword
{
    [Display(Name = "Mật khẩu hiện tại")]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Display(Name = "Mật khẩu mới")]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
    [StringLength(ValidationMessages.PasswordMaximumLength, MinimumLength = ValidationMessages.PasswordMinimumLength,
        ErrorMessage = ValidationMessages.PasswordLengthMessage)]
    [RegularExpression(ValidationMessages.PasswordPattern, ErrorMessage = ValidationMessages.PasswordPatternMessage)]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Display(Name = "Nhập lại mật khẩu mới")]
    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu mới.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Mật khẩu nhập lại không khớp.")]
    [DataType(DataType.Password)]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
