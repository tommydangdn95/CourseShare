using System.ComponentModel.DataAnnotations;
using CourseShare.App.Infrastructure.Http;
using CourseShare.Service.Dtos.Lessons;

namespace CourseShare.App.ViewModels.Lessons;

public sealed class LessonRequest
{
    [Required(ErrorMessage = "Vui lòng nhập tên bài giảng.")]
    [StringLength(200, ErrorMessage = "Tên bài giảng tối đa {1} ký tự.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(20000, ErrorMessage = "Nội dung tối đa {1} ký tự.")]
    public string? Content { get; set; }

    public bool IsPreview { get; set; }

    [Range(0, 86400, ErrorMessage = "Thời lượng video không hợp lệ.")]
    public int DurationSeconds { get; set; }

    public IFormFile? Video { get; set; }

    public LessonInput ToInput() => new(Title, Content, IsPreview, DurationSeconds, Video.ToFileUpload());
}
