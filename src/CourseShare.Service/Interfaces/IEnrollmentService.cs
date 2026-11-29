using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Enrollments;

namespace CourseShare.Service.Interfaces;

public interface IEnrollmentService
{
    Task<Result<EnrollmentOutcome>> EnrollAsync(int courseId, CancellationToken cancellationToken);

    Task<Result<EnrollmentOutcome>> CancelAsync(int courseId, CancellationToken cancellationToken);

    Task<MyLearningPage> GetMyLearningAsync(MyLearningFilter filter, CancellationToken cancellationToken);
}
