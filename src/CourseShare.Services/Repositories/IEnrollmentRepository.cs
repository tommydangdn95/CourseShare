using CourseShare.Services.Dtos.ApplicationDtos._Enrollment;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;

namespace CourseShare.Services.Repositories;

public interface IEnrollmentRepository
{
    Task<bool> EnrollAsync(Enrollment enrollment, bool isNewEnrollment, Course course);
    Task<bool> CancelAsync(Enrollment enrollment, Course course, Guid userId);
    Task<bool> UpdateAsync(Enrollment enrollment);
    Task<Enrollment?> GetAsync(Guid userId, Guid courseId);
    Task<Enrollment?> GetIncludingDeletedAsync(Guid userId, Guid courseId);
    Task<bool> ExistsAsync(Guid userId, Guid courseId);
    Task<int> CountAsync();
    Task<EnrollmentCountItem> CountByStatusAsync(Guid userId);
    Task<List<EnrollmentItem>> GetListAsync(GetListEnrollmentCriteria criteria);
}
