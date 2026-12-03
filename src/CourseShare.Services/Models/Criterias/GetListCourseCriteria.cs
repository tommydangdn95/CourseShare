using CourseShare.Services.Enums;

namespace CourseShare.Services.Models.Criterias;

public sealed class GetListCourseCriteria : PagedCriteria
{
    public string? Keyword { get; set; }
    public string? CategorySlug { get; set; }
    public CourseLevel? Level { get; set; }
    public CourseStatus? Status { get; set; }
    public Guid? InstructorId { get; set; }
    public CourseSortOrder SortOrder { get; set; } = CourseSortOrder.Newest;
}
