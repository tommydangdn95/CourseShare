using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CourseShare.Services.ViewModels._AccountViewModels;

public class UpdateProfile
{
    [Display(Name = "Họ tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(100, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Giới thiệu")]
    [StringLength(1000, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string? Bio { get; set; }

    [Display(Name = "Ảnh đại diện")]
    public IFormFile? Avatar { get; set; }

    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string RoleLabel { get; set; } = string.Empty;
    public int MaximumImageSizeInMegabytes { get; set; }
}
