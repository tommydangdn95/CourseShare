namespace CourseShare.Service.Common;

public sealed class PagedResult<TItem>
{
    private const int FirstPage = 1;

    public PagedResult(IReadOnlyList<TItem> items, int totalCount, int page, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }

    public IReadOnlyList<TItem> Items { get; }
    public int TotalCount { get; }
    public int Page { get; }
    public int PageSize { get; }

    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > FirstPage;
    public bool HasNextPage => Page < TotalPages;

    public static int NormalizePage(int requestedPage) => Math.Max(FirstPage, requestedPage);
}
