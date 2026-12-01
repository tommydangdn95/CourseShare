using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CourseShare.Services.ViewModels._LessonViewModels;

public class UpdateLesson : LessonForm
{
    public Guid LessonId { get; set; }

    [Display(Name = "Thay video (để trống nếu giữ video cũ)")]
    public IFormFile? Video { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string VideoUrl { get; set; } = string.Empty;
}
