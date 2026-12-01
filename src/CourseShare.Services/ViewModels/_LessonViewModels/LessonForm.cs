using System.ComponentModel.DataAnnotations;
using CourseShare.Services.Consts;

namespace CourseShare.Services.ViewModels._LessonViewModels;

public abstract class LessonForm
{
    public Guid CourseId { get; set; }

    [Display(Name = "Tên bài giảng")]
    [Required(ErrorMessage = "Vui lòng nhập tên bài giảng.")]
    [StringLength(200, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Nội dung")]
    [StringLength(20000, ErrorMessage = ValidationMessages.MaximumLengthMessage)]
    public string? Content { get; set; }

    [Display(Name = "Cho xem thử (khách chưa đăng ký vẫn xem được)")]
    public bool IsPreview { get; set; }

    [Range(0, UploadConst.MaximumDurationSeconds, ErrorMessage = "Thời lượng video không hợp lệ.")]
    public int DurationSeconds { get; set; }

    public string CourseTitle { get; set; } = string.Empty;
    public string ManagementBasePath { get; set; } = string.Empty;
    public int MaximumVideoSizeInMegabytes { get; set; }
}
