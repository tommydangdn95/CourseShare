using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Course;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;

namespace CourseShare.Services.Repositories;

public interface ICourseRepository
{
    Task<bool> CreateAsync(Course course, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Course course, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid courseId, Guid deletedBy, CancellationToken cancellationToken);
    Task<Course?> GetByIdAsync(Guid courseId, CancellationToken cancellationToken);
    Task<Course?> GetBySlugAsync(string slug, CancellationToken cancellationToken);
    Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken);
    Task<int> CountByCategoryAsync(Guid categoryId, CancellationToken cancellationToken);
    Task<int> CountAsync(Guid? instructorId, CourseStatus? status, CancellationToken cancellationToken);
    Task<int> SumEnrollmentsAsync(Guid instructorId, CancellationToken cancellationToken);
    Task<PagedResult<CourseItem>> GetListAsync(GetListCourseCriteria criteria, CancellationToken cancellationToken);
    Task<List<CourseItem>> GetPublishedByIdsAsync(IReadOnlyCollection<Guid> courseIds, CancellationToken cancellationToken);
    Task<CourseDetailItem?> GetDetailBySlugAsync(string slug, CancellationToken cancellationToken);
}
