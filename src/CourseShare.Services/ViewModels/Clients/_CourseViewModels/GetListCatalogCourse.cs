using CourseShare.Services.Enums;

namespace CourseShare.Services.ViewModels.Clients._CourseViewModels;

public class GetListCatalogCourse
{
    public const int RowsPerPage = 12;

    public string? Keyword { get; set; }
    public string? Category { get; set; }
    public CourseLevel? Level { get; set; }
    public CourseSortOrder SortOrder { get; set; } = CourseSortOrder.Newest;
    public int Page { get; set; } = 1;
}
