using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Categories;
using CourseShare.Service.Dtos.Courses;
using CourseShare.Service.Dtos.Enrollments;
using CourseShare.Service.Dtos.Lessons;
using CourseShare.Service.Dtos.Users;

namespace CourseShare.App.ViewModels.Fragments;

public sealed record PaginationViewModel(int Page, int TotalPages)
{
    private const int VisiblePageRadius = 2;

    public bool IsVisible => TotalPages > 1;
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;

    public IEnumerable<int> VisiblePages
    {
        get
        {
            var firstPage = Math.Max(1, Page - VisiblePageRadius);
            var lastPage = Math.Min(TotalPages, Page + VisiblePageRadius);
            return Enumerable.Range(firstPage, Math.Max(0, lastPage - firstPage + 1));
        }
    }

    public static PaginationViewModel From<TItem>(PagedResult<TItem> pagedResult) =>
        new(pagedResult.Page, pagedResult.TotalPages);
}

public sealed record EmptyStateViewModel(string Message, string? ActionText = null, string? ActionUrl = null);

public sealed record CourseGridViewModel(IReadOnlyList<CourseCard> Courses, EmptyStateViewModel EmptyState);

public sealed record CourseSearchResultViewModel(PagedResult<CourseCard> Result, string? Keyword);

public sealed record CourseDetailViewModel(CourseDetailView Detail, string ManageBasePath);

public sealed record MyLearningViewModel(MyLearningPage Page, MyLearningFilter SelectedFilter);

public sealed record ManagedCourseTableViewModel(PagedResult<ManagedCourseItem> Result, string AreaBasePath, bool ShowInstructor);

public sealed record LessonTableViewModel(ManagedLessonList LessonList, string AreaBasePath);

public sealed record CategoryTableViewModel(IReadOnlyList<CategorySummary> Categories);

public sealed record UserTableViewModel(PagedResult<UserListItem> Result);
