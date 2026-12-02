namespace CourseShare.Services.Dtos;

public sealed class Paging
{
    public const int FirstPage = 1;

    public Paging(int pageNumber, int pageSize, int totalPages, int totalRecords)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = totalPages;
        TotalRecords = totalRecords;
    }

    public int PageNumber { get; }
    public int PageSize { get; }
    public int TotalPages { get; }
    public int TotalRecords { get; }

    public bool HasPreviousPage
    {
        get
        {
            return PageNumber > FirstPage;
        }
    }

    public bool HasNextPage
    {
        get
        {
            return PageNumber < TotalPages;
        }
    }

    public static Paging Empty
    {
        get
        {
            return new(FirstPage, 0, 0, 0);
        }
    }

    public static Paging GetPaging(int pageNumber, int pageSize, int totalRecords)
    {
        var totalPages = pageSize <= 0 ? 0 : (int)Math.Ceiling(totalRecords / (double)pageSize);
        return new Paging(pageNumber, pageSize, totalPages, totalRecords);
    }

    public static int NormalizePage(int requestedPage)
    {
        return Math.Max(FirstPage, requestedPage);
    }
}
