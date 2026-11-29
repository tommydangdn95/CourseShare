using System.ComponentModel.DataAnnotations;

namespace CourseShare.App.ViewModels.Enrollments;

public sealed class EnrollmentRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Khóa học không hợp lệ.")]
    public int CourseId { get; set; }
}
