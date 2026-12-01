using CourseShare.Services.Enums;

namespace CourseShare.Services.ViewModels._CourseViewModels;

public class GetListCourse
{
    public const int DefaultRowsPerPage = 20;

    public string? Keyword { get; set; }
    public CourseStatus? Status { get; set; }
    public Guid? InstructorId { get; set; }
    public int Page { get; set; } = 1;
    public int RowsPerPage { get; set; } = DefaultRowsPerPage;
}
