using CourseShare.Services.Dtos.ApplicationDtos._Lesson;
using CourseShare.Services.Models;

namespace CourseShare.Services.Repositories;

public interface ILessonRepository
{
    Task<bool> CreateAsync(Lesson lesson, Course course);
    Task<bool> UpdateAsync(Lesson lesson, Course course);
    Task<bool> DeleteAsync(Lesson lesson, Course course, Guid deletedBy);
    Task<bool> ReorderAsync(IReadOnlyList<Lesson> lessons);
    Task<Lesson?> GetByIdAsync(Guid lessonId);
    Task<List<Lesson>> GetTrackedByCourseAsync(Guid courseId);
    Task<List<LessonItem>> GetListByCourseAsync(Guid courseId);
    Task<int> GetMaxOrderIndexAsync(Guid courseId);
    Task<int> CountByInstructorAsync(Guid instructorId);
}
