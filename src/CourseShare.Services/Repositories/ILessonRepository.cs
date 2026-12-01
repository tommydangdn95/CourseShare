using CourseShare.Services.Dtos.ApplicationDtos._Lesson;
using CourseShare.Services.Models;

namespace CourseShare.Services.Repositories;

public interface ILessonRepository
{
    Task<bool> CreateAsync(Lesson lesson, Course course, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Lesson lesson, Course course, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Lesson lesson, Course course, Guid deletedBy, CancellationToken cancellationToken);
    Task<bool> ReorderAsync(IReadOnlyList<Lesson> lessons, CancellationToken cancellationToken);
    Task<Lesson?> GetByIdAsync(Guid lessonId, CancellationToken cancellationToken);
    Task<List<Lesson>> GetTrackedByCourseAsync(Guid courseId, CancellationToken cancellationToken);
    Task<List<LessonItem>> GetListByCourseAsync(Guid courseId, CancellationToken cancellationToken);
    Task<int> GetMaxOrderIndexAsync(Guid courseId, CancellationToken cancellationToken);
    Task<int> CountAsync(Guid? instructorId, CancellationToken cancellationToken);
}
