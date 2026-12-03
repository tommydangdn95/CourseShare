using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Course;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;

namespace CourseShare.Services.Repositories;

public interface ICourseRepository
{
    Task<bool> CreateAsync(Course course);
    Task<bool> UpdateAsync(Course course);
    Task<bool> DeleteAsync(Guid courseId, Guid deletedBy);
    Task<Course?> GetByIdAsync(Guid courseId);
    Task<Course?> GetBySlugAsync(string slug);
    Task<Guid?> GetIdBySlugAsync(string slug);
    Task<bool> SlugExistsAsync(string slug);
    Task<int> CountByCategoryAsync(Guid categoryId);
    Task<int> CountAsync(Guid? instructorId, CourseStatus? status);
    Task<int> SumEnrollmentsAsync(Guid instructorId);
    Task<PagedResult<CourseItem>> GetListAsync(GetListCourseCriteria criteria);
    Task<List<CourseItem>> GetPublishedByIdsAsync(IReadOnlyCollection<Guid> courseIds);
    Task<CourseDetailItem?> GetDetailBySlugAsync(string slug);
}
