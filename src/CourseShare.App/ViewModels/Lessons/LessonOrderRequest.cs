using System.ComponentModel.DataAnnotations;

namespace CourseShare.App.ViewModels.Lessons;

public sealed class LessonOrderRequest
{
    [Required(ErrorMessage = "Thiếu danh sách bài giảng.")]
    public List<int> LessonIds { get; set; } = new();
}
