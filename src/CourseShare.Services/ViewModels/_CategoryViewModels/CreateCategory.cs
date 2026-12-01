using System.ComponentModel.DataAnnotations;

namespace CourseShare.Services.ViewModels._CategoryViewModels;

public class CreateCategory
{
    public const int MaximumDisplayOrder = 9999;

    [Display(Name = "Tên danh mục")]
    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    [StringLength(100, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Mô tả")]
    [StringLength(500, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string? Description { get; set; }

    [Display(Name = "Thứ tự hiển thị")]
    [Range(0, MaximumDisplayOrder, ErrorMessage = "Thứ tự hiển thị từ {1} đến {2}.")]
    public int DisplayOrder { get; set; }
}
