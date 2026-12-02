namespace CourseShare.Services.Dtos;

public sealed class PagedResult<TItem>
{
    public PagedResult(IReadOnlyList<TItem> items, int totalCount, int page, int rowsPerPage)
    {
        Items = items;
        TotalCount = totalCount;
        Page = page;
        RowsPerPage = rowsPerPage;
    }

    public IReadOnlyList<TItem> Items { get; }
    public int TotalCount { get; }
    public int Page { get; }
    public int RowsPerPage { get; }

    public Paging ToPaging()
    {
        return Paging.GetPaging(Page, RowsPerPage, TotalCount);
    }
}
