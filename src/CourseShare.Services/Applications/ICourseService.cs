using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels._CourseViewModels;

namespace CourseShare.Services.Applications;

public interface ICourseService
{
    Task<CourseListFilter> GetListFilterAsync(bool isAdmin, CancellationToken cancellationToken);
    Task<IResultData<CourseList>> GetListAsync(GetListCourse query, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<CreateCourse> GetForCreateAsync(bool isAdmin, CancellationToken cancellationToken);
    Task<IResultData<UpdateCourse>> GetForEditAsync(Guid courseId, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResultData<Guid>> CreateAsync(CreateCourse model, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResult> UpdateAsync(UpdateCourse model, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResult> UpdateStatusAsync(UpdateCourseStatus model, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResult> DeleteAsync(DeleteCourse model, Guid userId, bool isAdmin, CancellationToken cancellationToken);
}
