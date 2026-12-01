using CourseShare.Services.Dtos.ApplicationDtos._Enrollment;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;

namespace CourseShare.Services.Repositories;

public interface IEnrollmentRepository
{
    Task<bool> EnrollAsync(Enrollment enrollment, bool isNewEnrollment, Course course, CancellationToken cancellationToken);
    Task<bool> CancelAsync(Enrollment enrollment, Course course, Guid userId, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Enrollment enrollment, CancellationToken cancellationToken);
    Task<Enrollment?> GetAsync(Guid userId, Guid courseId, CancellationToken cancellationToken);
    Task<Enrollment?> GetIncludingDeletedAsync(Guid userId, Guid courseId, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid userId, Guid courseId, CancellationToken cancellationToken);
    Task<int> CountAsync(CancellationToken cancellationToken);
    Task<EnrollmentCountItem> CountByStatusAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<EnrollmentItem>> GetListAsync(GetListEnrollmentCriteria criteria, CancellationToken cancellationToken);
}
