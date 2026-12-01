using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels.Clients._LearningViewModels;

namespace CourseShare.Services.Applications;

public interface ILearningService
{
    Task<IResultData<LearningCourseList>> GetListAsync(GetListLearning query, Guid userId, CancellationToken cancellationToken);
    Task<IResultData<LearningCourse>> GetCourseAsync(string courseSlug, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResultData<LearningPage>> GetLessonAsync(GetLearningLesson query, Guid userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResultData<ProgressSummary>> CompleteAsync(UpdateLessonProgress model, Guid userId, CancellationToken cancellationToken);
    Task<IResultData<ProgressSummary>> UncompleteAsync(UpdateLessonProgress model, Guid userId, CancellationToken cancellationToken);
}
