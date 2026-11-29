using CourseShare.Domain.Enums;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Courses;

namespace CourseShare.Service.Interfaces;

public interface ICourseManagementService
{
    Task<PagedResult<ManagedCourseItem>> GetCoursesAsync(ManagedCourseQuery query, CancellationToken cancellationToken);

    Task<Result<CourseEditModel>> GetCourseAsync(int courseId, CancellationToken cancellationToken);

    Task<Result<CourseEditModel>> CreateAsync(CourseInput input, CancellationToken cancellationToken);

    Task<Result<CourseEditModel>> UpdateAsync(int courseId, CourseInput input, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(int courseId, bool confirmed, CancellationToken cancellationToken);

    Task<Result<CourseStatusOutcome>> ChangeStatusAsync(int courseId, CourseStatus status, CancellationToken cancellationToken);

    Task<IReadOnlyList<InstructorOption>> GetInstructorOptionsAsync(CancellationToken cancellationToken);
}
