using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels._LessonViewModels;

namespace CourseShare.Services.Applications;

public interface ILessonService
{
    Task<IResultData<LessonList>> GetListAsync(Guid courseId, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResultData<CreateLesson>> GetForCreateAsync(Guid courseId, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResultData<UpdateLesson>> GetForEditAsync(Guid lessonId, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResultData<Guid>> CreateAsync(CreateLesson model, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResultData<Guid>> UpdateAsync(UpdateLesson model, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResult> DeleteAsync(DeleteLesson model, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResult> ReorderAsync(ReorderLesson model, Guid userId, bool isAdmin, CancellationToken cancellationToken);
}
