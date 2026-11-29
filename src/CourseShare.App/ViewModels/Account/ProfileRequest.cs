using System.ComponentModel.DataAnnotations;
using CourseShare.App.Infrastructure.Http;
using CourseShare.Service.Dtos.Accounts;

namespace CourseShare.App.ViewModels.Account;

public sealed class ProfileRequest
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa {1} ký tự.")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Giới thiệu tối đa {1} ký tự.")]
    public string? Bio { get; set; }

    public IFormFile? Avatar { get; set; }

    public ProfileInput ToInput() => new(FullName, Bio, Avatar.ToFileUpload());
}
