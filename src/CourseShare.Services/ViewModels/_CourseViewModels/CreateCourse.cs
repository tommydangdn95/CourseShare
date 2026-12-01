using System.ComponentModel.DataAnnotations;
using CourseShare.Services.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseShare.Services.ViewModels._CourseViewModels;

public class CreateCourse
{
    [Display(Name = "Tên khóa học")]
    [Required(ErrorMessage = "Vui lòng nhập tên khóa học.")]
    [StringLength(200, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Danh mục")]
    [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
    public Guid? CategoryId { get; set; }

    [Display(Name = "Mô tả ngắn")]
    [Required(ErrorMessage = "Vui lòng nhập mô tả ngắn.")]
    [StringLength(500, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string ShortDescription { get; set; } = string.Empty;

    [Display(Name = "Mô tả chi tiết")]
    [StringLength(10000, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string? Description { get; set; }

    [Display(Name = "Trình độ")]
    public CourseLevel Level { get; set; } = CourseLevel.Beginner;

    [Display(Name = "Giảng viên")]
    public Guid? InstructorId { get; set; }

    [Display(Name = "Ảnh bìa")]
    public IFormFile? Thumbnail { get; set; }

    public List<SelectListItem> CategoryOptions { get; set; } = new();
    public List<SelectListItem> LevelOptions { get; set; } = new();
    public List<SelectListItem> InstructorOptions { get; set; } = new();
    public bool CanChooseInstructor { get; set; }
    public string ManagementBasePath { get; set; } = string.Empty;
    public int MaximumImageSizeInMegabytes { get; set; }
}
