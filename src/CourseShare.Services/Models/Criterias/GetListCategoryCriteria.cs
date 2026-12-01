namespace CourseShare.Services.Models.Criterias;

public sealed class GetListCategoryCriteria : PagedCriteria
{
    public string? Keyword { get; set; }
}
