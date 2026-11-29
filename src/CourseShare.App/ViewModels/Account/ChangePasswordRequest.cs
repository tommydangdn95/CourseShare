using System.ComponentModel.DataAnnotations;
using CourseShare.Service.Dtos.Accounts;

namespace CourseShare.App.ViewModels.Account;

public sealed class ChangePasswordRequest
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu mới phải có từ {2} đến {1} ký tự.")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu mới.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Mật khẩu nhập lại không khớp.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;

    public ChangePasswordCommand ToCommand() => new(CurrentPassword, NewPassword);
}
