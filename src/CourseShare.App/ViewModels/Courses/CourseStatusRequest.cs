using System.ComponentModel.DataAnnotations;
using CourseShare.Domain.Enums;

namespace CourseShare.App.ViewModels.Courses;

public sealed class CourseStatusRequest
{
    [EnumDataType(typeof(CourseStatus), ErrorMessage = "Trạng thái không hợp lệ.")]
    public CourseStatus Status { get; set; }
}
