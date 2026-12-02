using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels._CourseViewModels;

namespace CourseShare.Services.Applications;

public interface ICourseService
{
    Task<CourseListFilter> GetListFilterAsync(bool isAdmin);
    Task<IResultData<CourseList>> GetListAsync(GetListCourse query, Guid userId, bool isAdmin);
    Task<CreateCourse> GetForCreateAsync(bool isAdmin);
    Task<IResultData<UpdateCourse>> GetForEditAsync(Guid courseId, Guid userId, bool isAdmin);
    Task<IResultData<Guid>> CreateAsync(CreateCourse model, Guid userId, bool isAdmin);
    Task<IResult> UpdateAsync(UpdateCourse model, Guid userId, bool isAdmin);
    Task<IResult> UpdateStatusAsync(UpdateCourseStatus model, Guid userId, bool isAdmin);
    Task<IResult> DeleteAsync(DeleteCourse model, Guid userId, bool isAdmin);
}
