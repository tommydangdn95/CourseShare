using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels.Clients._EnrollmentViewModels;

namespace CourseShare.Services.Applications;

public interface IEnrollmentService
{
    Task<IResultData<EnrollmentResult>> CreateAsync(CreateEnrollment model, Guid userId, bool isStudent);
    Task<IResultData<EnrollmentResult>> DeleteAsync(DeleteEnrollment model, Guid userId);
}
