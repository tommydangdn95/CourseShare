using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Learning;

namespace CourseShare.Service.Interfaces;

public interface ILearningService
{
    Task<Result<LearningCourse>> GetAccessibleCourseAsync(string courseSlug, CancellationToken cancellationToken);

    Task<Result<LearningPage>> GetLearningPageAsync(string courseSlug, int? lessonId, CancellationToken cancellationToken);

    Task<Result<ProgressSummary>> SetLessonCompletionAsync(int lessonId, bool isCompleted, CancellationToken cancellationToken);
}
