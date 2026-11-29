using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Lessons;

namespace CourseShare.Service.Interfaces;

public interface ILessonManagementService
{
    Task<Result<ManagedLessonList>> GetLessonsAsync(int courseId, CancellationToken cancellationToken);

    Task<Result<LessonEditModel>> GetLessonAsync(int lessonId, CancellationToken cancellationToken);

    Task<Result<LessonEditModel>> CreateAsync(int courseId, LessonInput input, CancellationToken cancellationToken);

    Task<Result<LessonEditModel>> UpdateAsync(int lessonId, LessonInput input, CancellationToken cancellationToken);

    Task<Result<LessonDeletionOutcome>> DeleteAsync(int lessonId, CancellationToken cancellationToken);

    Task<Result> ReorderAsync(int courseId, IReadOnlyList<int> orderedLessonIds, CancellationToken cancellationToken);
}
