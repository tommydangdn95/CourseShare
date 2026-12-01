using System.ComponentModel.DataAnnotations;
using CourseShare.Services.Consts;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.ViewModels._UserViewModels;

public class CreateUser
{
    [Display(Name = "Họ tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(100, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = ValidationMessages.InvalidEmailMessage)]
    [StringLength(256, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Vai trò")]
    [Required(ErrorMessage = "Vui lòng chọn vai trò.")]
    public string Role { get; set; } = RoleConst.Student;

    [Display(Name = "Mật khẩu")]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(ValidationMessages.PasswordMaximumLength, MinimumLength = ValidationMessages.PasswordMinimumLength,
        ErrorMessage = ValidationMessages.PasswordLengthMessage)]
    [RegularExpression(ValidationMessages.PasswordPattern, ErrorMessage = ValidationMessages.PasswordPatternMessage)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Nhập lại mật khẩu")]
    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu.")]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu nhập lại không khớp.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;

    public List<SelectListItem> RoleOptions { get; set; } = new();
}
