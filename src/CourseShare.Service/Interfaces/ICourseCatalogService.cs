using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Courses;

namespace CourseShare.Service.Interfaces;

public interface ICourseCatalogService
{
    Task<HomePage> GetHomePageAsync(IReadOnlyList<int> recentlyViewedCourseIds, CancellationToken cancellationToken);

    Task<PagedResult<CourseCard>> SearchAsync(CourseSearchQuery query, CancellationToken cancellationToken);

    Task<Result<CourseDetailView>> GetCourseDetailAsync(string slug, CancellationToken cancellationToken);

    Task<Result<InstructorProfile>> GetInstructorProfileAsync(string instructorId, CancellationToken cancellationToken);
}
