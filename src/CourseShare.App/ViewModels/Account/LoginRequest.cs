using System.ComponentModel.DataAnnotations;
using CourseShare.Service.Dtos.Accounts;

namespace CourseShare.App.ViewModels.Account;

public sealed class LoginRequest
{
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }

    public SignInCommand ToCommand() => new((Email ?? string.Empty).Trim(), Password, RememberMe);
}
