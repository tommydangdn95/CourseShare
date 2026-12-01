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

    public async Task<bool> EnrollAsync(Enrollment enrollment, bool isNewEnrollment, Course course, CancellationToken cancellationToken)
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
        return await _dbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> CancelAsync(Enrollment enrollment, Course course, Guid userId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        await _dbContext.LessonProgresses
            .Where(progress => progress.UserId == enrollment.UserId && progress.CourseId == enrollment.CourseId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(progress => progress.IsDeleted, true)
                .SetProperty(progress => progress.DeletedDate, now)
                .SetProperty(progress => progress.DeletedBy, userId)
                .SetProperty(progress => progress.UpdatedDate, now)
                .SetProperty(progress => progress.UpdatedBy, userId), cancellationToken);

        _dbContext.Enrollments.Update(enrollment);
        _dbContext.Courses.Update(course);
        var affectedRows = await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> UpdateAsync(Enrollment enrollment, CancellationToken cancellationToken)
    {
        _dbContext.Enrollments.Update(enrollment);
        return await _dbContext.SaveChangesAsync(cancellationToken) > 0;
    }

    public Task<Enrollment?> GetAsync(Guid userId, Guid courseId, CancellationToken cancellationToken) =>
        _dbContext.Enrollments
            .FirstOrDefaultAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId, cancellationToken);

    public Task<Enrollment?> GetIncludingDeletedAsync(Guid userId, Guid courseId, CancellationToken cancellationToken) =>
        _dbContext.Enrollments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId, cancellationToken);

    public Task<bool> ExistsAsync(Guid userId, Guid courseId, CancellationToken cancellationToken) =>
        _dbContext.Enrollments
            .AnyAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId, cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken) =>
        (from enrollment in _dbContext.Enrollments.AsNoTracking()
         join course in _dbContext.Courses on enrollment.CourseId equals course.Id
         select enrollment.Id)
        .CountAsync(cancellationToken);

    public async Task<EnrollmentCountItem> CountByStatusAsync(Guid userId, CancellationToken cancellationToken)
    {
        var enrollments = PublishedEnrollmentsOf(userId);
        return new EnrollmentCountItem
        {
            LearningCount = await enrollments.CountAsync(enrollment => enrollment.CompletedDate == null, cancellationToken),
            CompletedCount = await enrollments.CountAsync(enrollment => enrollment.CompletedDate != null, cancellationToken)
        };
    }

    public Task<List<EnrollmentItem>> GetListAsync(GetListEnrollmentCriteria criteria, CancellationToken cancellationToken)
    {
        var isCompleted = criteria.Status == LearningStatus.Completed;
        var query =
            from enrollment in _dbContext.Enrollments.AsNoTracking()
            where enrollment.UserId == criteria.UserId && (enrollment.CompletedDate != null) == isCompleted
            join course in _dbContext.Courses on enrollment.CourseId equals course.Id
            where course.Status == CourseStatus.Published
            join instructor in _dbContext.Users on course.InstructorId equals instructor.Id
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

        return query.ToListAsync(cancellationToken);
    }

    private IQueryable<Enrollment> PublishedEnrollmentsOf(Guid userId) =>
        from enrollment in _dbContext.Enrollments.AsNoTracking()
        where enrollment.UserId == userId
        join course in _dbContext.Courses on enrollment.CourseId equals course.Id
        where course.Status == CourseStatus.Published
        select enrollment;
}
