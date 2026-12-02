using CourseShare.Services.Models;

namespace CourseShare.Services.Repositories;

public interface ILessonProgressRepository
{
    Task<bool> CreateAsync(LessonProgress progress);
    Task<bool> UpdateAsync(LessonProgress progress);
    Task<LessonProgress?> GetIncludingDeletedAsync(Guid userId, Guid lessonId);
    Task<List<Guid>> GetCompletedLessonIdsAsync(Guid userId, Guid courseId);
}
