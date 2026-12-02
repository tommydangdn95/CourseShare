using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels.Clients._CourseViewModels;

namespace CourseShare.Services.Applications;

public interface ICatalogService
{
    Task<HomePage> GetHomeAsync(IReadOnlyList<Guid> recentlyViewedCourseIds);
    Task<CatalogFilter> GetFilterAsync();
    Task<IResultData<CourseCardList>> GetListAsync(GetListCatalogCourse query);
    Task<IResultData<CourseDetailPage>> GetDetailAsync(string slug, Guid? userId, bool isAdmin, bool isStudent);
    Task<IResultData<InstructorDetail>> GetInstructorAsync(Guid instructorId);
}
