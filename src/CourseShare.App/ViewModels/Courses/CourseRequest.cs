using System.ComponentModel.DataAnnotations;
using CourseShare.App.Infrastructure.Http;
using CourseShare.Domain.Enums;
using CourseShare.Service.Dtos.Courses;

namespace CourseShare.App.ViewModels.Courses;

public sealed class CourseRequest
{
    [Required(ErrorMessage = "Vui lòng nhập tên khóa học.")]
    [StringLength(200, ErrorMessage = "Tên khóa học tối đa {1} ký tự.")]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mô tả ngắn.")]
    [StringLength(500, ErrorMessage = "Mô tả ngắn tối đa {1} ký tự.")]
    public string ShortDescription { get; set; } = string.Empty;

    [StringLength(10000, ErrorMessage = "Mô tả chi tiết tối đa {1} ký tự.")]
    public string? Description { get; set; }

    [EnumDataType(typeof(CourseLevel), ErrorMessage = "Trình độ không hợp lệ.")]
    public CourseLevel Level { get; set; }

    public string? InstructorId { get; set; }

    public IFormFile? Thumbnail { get; set; }

    public CourseInput ToInput() =>
        new(Title, CategoryId, ShortDescription, Description, Level, InstructorId, Thumbnail.ToFileUpload());
}
