using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels.Clients._CourseViewModels;

namespace CourseShare.Services.Applications;

public interface ICatalogService
{
    Task<HomePage> GetHomeAsync(IReadOnlyList<Guid> recentlyViewedCourseIds, CancellationToken cancellationToken);
    Task<CatalogFilter> GetFilterAsync(CancellationToken cancellationToken);
    Task<IResultData<CourseCardList>> GetListAsync(GetListCatalogCourse query, CancellationToken cancellationToken);
    Task<IResultData<CourseDetailPage>> GetDetailAsync(string slug, Guid? userId, bool isAdmin, bool isStudent,
        CancellationToken cancellationToken);
    Task<IResultData<InstructorDetail>> GetInstructorAsync(Guid instructorId, CancellationToken cancellationToken);
}
