namespace CourseShare.Services.Models.Criterias;

public abstract class PagedCriteria
{
    public int Page { get; set; } = 1;
    public int RowsPerPage { get; set; } = 20;
}
