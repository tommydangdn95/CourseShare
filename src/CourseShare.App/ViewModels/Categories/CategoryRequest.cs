using System.ComponentModel.DataAnnotations;
using CourseShare.Service.Dtos.Categories;

namespace CourseShare.App.ViewModels.Categories;

public sealed class CategoryRequest
{
    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    [StringLength(100, ErrorMessage = "Tên danh mục tối đa {1} ký tự.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Mô tả tối đa {1} ký tự.")]
    public string? Description { get; set; }

    [Range(0, 9999, ErrorMessage = "Thứ tự hiển thị từ {1} đến {2}.")]
    public int DisplayOrder { get; set; }

    public CategoryInput ToInput() => new(Name, Description, DisplayOrder);
}
