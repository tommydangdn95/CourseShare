namespace CourseShare.Services.ViewModels._CategoryViewModels;

public class GetListCategory
{
    public const int DefaultRowsPerPage = 20;

    public string? Keyword { get; set; }
    public int Page { get; set; } = 1;
    public int RowsPerPage { get; set; } = DefaultRowsPerPage;
}
