using CourseShare.Services.Dtos;

namespace CourseShare.App.Infrastructure.Presentation;

public static class PagingExtensions
{
    private const int VisiblePageRadius = 2;

    public static bool IsVisible(this Paging paging)
    {
        return paging.TotalPages > 1;
    }

    public static IEnumerable<int> VisiblePages(this Paging paging)
    {
        var firstPage = Math.Max(Paging.FirstPage, paging.PageNumber - VisiblePageRadius);
        var lastPage = Math.Min(paging.TotalPages, paging.PageNumber + VisiblePageRadius);
        return Enumerable.Range(firstPage, Math.Max(0, lastPage - firstPage + 1));
    }
}
