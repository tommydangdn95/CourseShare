using CourseShare.Services.Models;

namespace CourseShare.Services.Repositories;

public interface ILessonProgressRepository
{
    Task<bool> CreateAsync(LessonProgress progress, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(LessonProgress progress, CancellationToken cancellationToken);
    Task<LessonProgress?> GetIncludingDeletedAsync(Guid userId, Guid lessonId, CancellationToken cancellationToken);
    Task<List<Guid>> GetCompletedLessonIdsAsync(Guid userId, Guid courseId, CancellationToken cancellationToken);
}
