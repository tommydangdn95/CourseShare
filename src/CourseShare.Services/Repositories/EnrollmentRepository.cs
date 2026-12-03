using CourseShare.Services.Dtos.ApplicationDtos._Enrollment;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Models.Criterias;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Services.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly AppDbContext _dbContext;

    public EnrollmentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> EnrollAsync(Enrollment enrollment, bool isNewEnrollment, Course course)
    {
        if (isNewEnrollment)
        {
            _dbContext.Enrollments.Add(enrollment);
        }
        else
        {
            _dbContext.Enrollments.Update(enrollment);
        }

        _dbContext.Courses.Update(course);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> CancelAsync(Enrollment enrollment, Course course, Guid userId)
    {
        var now = DateTime.UtcNow;
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        await _dbContext.LessonProgresses
            .Where(progress => progress.UserId == enrollment.UserId && progress.CourseId == enrollment.CourseId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(progress => progress.IsDeleted, true)
                .SetProperty(progress => progress.DeletedDate, now)
                .SetProperty(progress => progress.DeletedBy, userId)
                .SetProperty(progress => progress.UpdatedDate, now)
                .SetProperty(progress => progress.UpdatedBy, userId));

        _dbContext.Enrollments.Update(enrollment);
        _dbContext.Courses.Update(course);
        var affectedRows = await _dbContext.SaveChangesAsync();

        await transaction.CommitAsync();
        return affectedRows > 0;
    }

    public async Task<bool> UpdateAsync(Enrollment enrollment)
    {
        _dbContext.Enrollments.Update(enrollment);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public Task<Enrollment?> GetAsync(Guid userId, Guid courseId)
    {
        return _dbContext.Enrollments
            .FirstOrDefaultAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId);
    }

    public Task<Enrollment?> GetIncludingDeletedAsync(Guid userId, Guid courseId)
    {
        return _dbContext.Enrollments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId);
    }

    public Task<bool> ExistsAsync(Guid userId, Guid courseId)
    {
        return _dbContext.Enrollments
            .AnyAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId);
    }

    public Task<int> CountAsync()
    {
        return (from enrollment in _dbContext.Enrollments.AsNoTracking()
            join course in _dbContext.Courses on enrollment.CourseId equals course.Id
            select enrollment.Id)
            .CountAsync();
    }

    public async Task<EnrollmentCountItem> CountByStatusAsync(Guid userId)
    {
        var enrollments = PublishedEnrollmentsOf(userId);
        return new EnrollmentCountItem
        {
            LearningCount = await enrollments.CountAsync(enrollment => enrollment.CompletedDate == null),
            CompletedCount = await enrollments.CountAsync(enrollment => enrollment.CompletedDate != null)
        };
    }

    public Task<List<EnrollmentItem>> GetListAsync(GetListEnrollmentCriteria criteria)
    {
        var isCompleted = criteria.Status == LearningStatus.Completed;
        var query =
            from enrollment in _dbContext.Enrollments.AsNoTracking()
            join course in _dbContext.Courses on enrollment.CourseId equals course.Id
            join instructor in _dbContext.Users on course.InstructorId equals instructor.Id
            where enrollment.UserId == criteria.UserId
                && (enrollment.CompletedDate != null) == isCompleted
                && course.Status == CourseStatus.Published
            orderby enrollment.LastAccessedDate ?? enrollment.CreatedDate descending
            select new EnrollmentItem
            {
                CourseId = course.Id,
                Title = course.Title,
                Slug = course.Slug,
                ThumbnailPath = course.ThumbnailPath,
                InstructorName = instructor.FullName,
                LessonCount = course.LessonCount,
                CompletedLessonCount = _dbContext.LessonProgresses
                    .Count(progress => progress.UserId == criteria.UserId && progress.CourseId == course.Id),
                EnrolledDate = enrollment.CreatedDate,
                LastAccessedDate = enrollment.LastAccessedDate,
                CompletedDate = enrollment.CompletedDate
            };

        return query.ToListAsync();
    }

    private IQueryable<Enrollment> PublishedEnrollmentsOf(Guid userId)
    {
        return from enrollment in _dbContext.Enrollments.AsNoTracking()
            join course in _dbContext.Courses on enrollment.CourseId equals course.Id
            where enrollment.UserId == userId && course.Status == CourseStatus.Published
            select enrollment;
    }
}
