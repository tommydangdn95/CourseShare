using CourseShare.Services.Dtos.ApplicationDtos._Lesson;
using CourseShare.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Services.Repositories;

public class LessonRepository : ILessonRepository
{
    private readonly AppDbContext _dbContext;

    public LessonRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> CreateAsync(Lesson lesson, Course course, CancellationToken cancellationToken)
    {
        _dbContext.Lessons.Add(lesson);
        _dbContext.Courses.Update(course);
        return await _dbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> UpdateAsync(Lesson lesson, Course course, CancellationToken cancellationToken)
    {
        _dbContext.Lessons.Update(lesson);
        _dbContext.Courses.Update(course);
        return await _dbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteAsync(Lesson lesson, Course course, Guid deletedBy, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        await _dbContext.LessonProgresses
            .Where(progress => progress.LessonId == lesson.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(progress => progress.IsDeleted, true)
                .SetProperty(progress => progress.DeletedDate, now)
                .SetProperty(progress => progress.DeletedBy, deletedBy)
                .SetProperty(progress => progress.UpdatedDate, now)
                .SetProperty(progress => progress.UpdatedBy, deletedBy), cancellationToken);

        await _dbContext.Enrollments
            .Where(enrollment => enrollment.LastAccessedLessonId == lesson.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(enrollment => enrollment.LastAccessedLessonId, (Guid?)null)
                .SetProperty(enrollment => enrollment.UpdatedDate, now)
                .SetProperty(enrollment => enrollment.UpdatedBy, deletedBy), cancellationToken);

        _dbContext.Lessons.Update(lesson);
        _dbContext.Courses.Update(course);
        var affectedRows = await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> ReorderAsync(IReadOnlyList<Lesson> lessons, CancellationToken cancellationToken)
    {
        _dbContext.Lessons.UpdateRange(lessons);
        return await _dbContext.SaveChangesAsync(cancellationToken) >= 0;
    }

    public Task<Lesson?> GetByIdAsync(Guid lessonId, CancellationToken cancellationToken) =>
        _dbContext.Lessons.FirstOrDefaultAsync(lesson => lesson.Id == lessonId, cancellationToken);

    public Task<List<Lesson>> GetTrackedByCourseAsync(Guid courseId, CancellationToken cancellationToken) =>
        _dbContext.Lessons
            .Where(lesson => lesson.CourseId == courseId)
            .OrderBy(lesson => lesson.OrderIndex)
            .ToListAsync(cancellationToken);

    public Task<List<LessonItem>> GetListByCourseAsync(Guid courseId, CancellationToken cancellationToken) =>
        _dbContext.Lessons.AsNoTracking()
            .Where(lesson => lesson.CourseId == courseId)
            .OrderBy(lesson => lesson.OrderIndex)
            .Select(lesson => new LessonItem
            {
                LessonId = lesson.Id,
                CourseId = lesson.CourseId,
                Title = lesson.Title,
                DurationSeconds = lesson.DurationSeconds,
                FileSizeBytes = lesson.FileSizeBytes,
                IsPreview = lesson.IsPreview,
                OrderIndex = lesson.OrderIndex
            })
            .ToListAsync(cancellationToken);

    public async Task<int> GetMaxOrderIndexAsync(Guid courseId, CancellationToken cancellationToken) =>
        await _dbContext.Lessons
            .Where(lesson => lesson.CourseId == courseId)
            .MaxAsync(lesson => (int?)lesson.OrderIndex, cancellationToken) ?? 0;

    public Task<int> CountAsync(Guid? instructorId, CancellationToken cancellationToken)
    {
        var query =
            from lesson in _dbContext.Lessons.AsNoTracking()
            join course in _dbContext.Courses on lesson.CourseId equals course.Id
            select new { lesson, course };

        if (instructorId.HasValue)
        {
            query = query.Where(row => row.course.InstructorId == instructorId.Value);
        }

        return query.CountAsync(cancellationToken);
    }
}
