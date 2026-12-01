using CourseShare.Services.Enums;

namespace CourseShare.Services.ViewModels._CourseViewModels;

public class UpdateCourseStatus
{
    public Guid CourseId { get; set; }
    public CourseStatus Status { get; set; }
}
