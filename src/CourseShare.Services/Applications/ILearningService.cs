using CourseShare.Services.Dtos;
using CourseShare.Services.ViewModels.Clients._LearningViewModels;

namespace CourseShare.Services.Applications;

public interface ILearningService
{
    Task<IResultData<LearningCourseList>> GetListAsync(GetListLearning query, Guid userId);
    Task<IResultData<LearningCourse>> GetCourseAsync(string courseSlug, Guid userId, bool isAdmin);
    Task<IResultData<LearningPage>> GetLessonAsync(GetLearningLesson query, Guid userId, bool isAdmin);
    Task<IResultData<ProgressSummary>> CompleteAsync(UpdateLessonProgress model, Guid userId);
    Task<IResultData<ProgressSummary>> UncompleteAsync(UpdateLessonProgress model, Guid userId);
}
