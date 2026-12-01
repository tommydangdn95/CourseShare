using CourseShare.Domain.Data;
using CourseShare.Domain.Entities;
using CourseShare.Domain.Enums;
using CourseShare.Service.Caching;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Enrollments;
using CourseShare.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Service.Implementations;

public sealed class EnrollmentService : IEnrollmentService
{
    private const int FullProgressPercent = 100;

    private readonly AppDbContext _dbContext;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _timeProvider;
    private readonly ICatalogCache _catalogCache;

    public EnrollmentService(AppDbContext dbContext, ICurrentUser currentUser, TimeProvider timeProvider,
        ICatalogCache catalogCache)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _timeProvider = timeProvider;
        _catalogCache = catalogCache;
    }

    public async Task<Result<EnrollmentOutcome>> EnrollAsync(int courseId, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsStudent || _currentUser.UserId is null)
        {
            return Result<EnrollmentOutcome>.From(Result.Forbidden("Chỉ tài khoản học viên mới đăng ký được khóa học."));
        }

        var course = await _dbContext.Courses
            .FirstOrDefaultAsync(existing => existing.Id == courseId && existing.Status == CourseStatus.Published, cancellationToken);
        if (course is null)
        {
            return Result<EnrollmentOutcome>.From(Result.NotFound("Khóa học không tồn tại hoặc chưa được công khai."));
        }

        var userId = _currentUser.UserId;
        var enrollment = await _dbContext.Enrollments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(existing => existing.UserId == userId && existing.CourseId == courseId, cancellationToken);

        if (enrollment is { IsDeleted: false })
        {
            return Result<EnrollmentOutcome>.Success(new EnrollmentOutcome(course.EnrollmentCount), "Bạn đã đăng ký khóa học này.");
        }

        try
        {
            await SaveEnrollmentAsync(course, enrollment, userId, cancellationToken);
        }
        catch (DbUpdateException)
        {
            var currentCount = await _dbContext.Courses.AsNoTracking()
                .Where(existing => existing.Id == courseId)
                .Select(existing => existing.EnrollmentCount)
                .FirstAsync(cancellationToken);
            return Result<EnrollmentOutcome>.Success(new EnrollmentOutcome(currentCount), "Bạn đã đăng ký khóa học này.");
        }

        _catalogCache.InvalidateCourse(course.Id, course.Slug);
        return Result<EnrollmentOutcome>.Success(new EnrollmentOutcome(course.EnrollmentCount), "Đã đăng ký khóa học.");
    }

    public async Task<Result<EnrollmentOutcome>> CancelAsync(int courseId, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        var enrollment = userId is null
            ? null
            : await _dbContext.Enrollments
                .FirstOrDefaultAsync(existing => existing.UserId == userId && existing.CourseId == courseId, cancellationToken);
        if (enrollment is null)
        {
            return Result<EnrollmentOutcome>.From(Result.NotFound("Bạn chưa đăng ký khóa học này."));
        }

        var course = await _dbContext.Courses.IgnoreQueryFilters()
            .FirstAsync(existing => existing.Id == courseId, cancellationToken);
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        await _dbContext.LessonProgresses
            .Where(progress => progress.UserId == userId && progress.CourseId == courseId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(progress => progress.IsDeleted, true)
                .SetProperty(progress => progress.DeletedAt, now)
                .SetProperty(progress => progress.UpdatedAt, now), cancellationToken);

        _dbContext.Enrollments.Remove(enrollment);
        course.EnrollmentCount = Math.Max(0, course.EnrollmentCount - 1);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        _catalogCache.InvalidateCourse(course.Id, course.Slug);

        return Result<EnrollmentOutcome>.Success(new EnrollmentOutcome(course.EnrollmentCount), "Đã hủy đăng ký khóa học.");
    }

    public async Task<MyLearningPage> GetMyLearningAsync(MyLearningFilter filter, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        var enrolledCourses =
            from enrollment in _dbContext.Enrollments.AsNoTracking()
            where enrollment.UserId == userId
            join course in _dbContext.Courses on enrollment.CourseId equals course.Id
            where course.Status == CourseStatus.Published
            join instructor in _dbContext.Users on course.InstructorId equals instructor.Id
            select new { Enrollment = enrollment, Course = course, InstructorName = instructor.FullName };

        var learningCount = await enrolledCourses.CountAsync(item => item.Enrollment.CompletedAt == null, cancellationToken);
        var completedCount = await enrolledCourses.CountAsync(item => item.Enrollment.CompletedAt != null, cancellationToken);

        var filteredCourses = filter == MyLearningFilter.Completed
            ? enrolledCourses.Where(item => item.Enrollment.CompletedAt != null)
            : enrolledCourses.Where(item => item.Enrollment.CompletedAt == null);

        var rows = await filteredCourses
            .OrderByDescending(item => item.Enrollment.LastAccessedAt ?? item.Enrollment.CreatedAt)
            .Select(item => new
            {
                item.Course.Id,
                item.Course.Title,
                item.Course.Slug,
                item.Course.ThumbnailPath,
                item.InstructorName,
                item.Course.LessonCount,
                item.Enrollment.CreatedAt,
                item.Enrollment.CompletedAt,
                CompletedLessonCount = _dbContext.LessonProgresses
                    .Count(progress => progress.UserId == userId && progress.CourseId == item.Course.Id)
            })
            .ToListAsync(cancellationToken);

        var courses = rows
            .Select(row => new MyLearningItem(
                row.Id,
                row.Title,
                row.Slug,
                MediaUrls.ForImage(row.ThumbnailPath),
                row.InstructorName,
                row.CompletedLessonCount,
                row.LessonCount,
                CalculatePercent(row.CompletedLessonCount, row.LessonCount),
                row.CreatedAt,
                row.CompletedAt))
            .ToList();

        return new MyLearningPage(new MyLearningCounts(learningCount, completedCount), courses);
    }

    private async Task SaveEnrollmentAsync(Course course, Enrollment? deletedEnrollment, string userId,
        CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        if (deletedEnrollment is null)
        {
            _dbContext.Enrollments.Add(new Enrollment { UserId = userId, CourseId = course.Id });
        }
        else
        {
            deletedEnrollment.RestoreAsNewEnrollment(now);
        }

        course.EnrollmentCount += 1;
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static int CalculatePercent(int completedLessonCount, int lessonCount) =>
        lessonCount == 0 ? 0 : Math.Min(FullProgressPercent, (int)Math.Round(completedLessonCount * 100.0 / lessonCount));
}
