using CourseShare.Domain.Common;
using CourseShare.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Domain.Data.Seed.Seeders;

public sealed class EnrollmentSeeder : IDataSeeder
{
    private readonly AppDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly TimeProvider _timeProvider;

    public EnrollmentSeeder(AppDbContext dbContext, UserManager<ApplicationUser> userManager, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _timeProvider = timeProvider;
    }

    public int Order => 5;

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        foreach (var sampleEnrollment in SampleCatalog.Enrollments)
        {
            var student = await _userManager.FindByEmailAsync(sampleEnrollment.StudentEmail);
            var slug = SlugGenerator.Generate(sampleEnrollment.CourseTitle, CourseSeeder.SlugMaximumLength);
            var course = await _dbContext.Courses.FirstOrDefaultAsync(existing => existing.Slug == slug, cancellationToken);
            if (student is null || course is null)
            {
                continue;
            }

            var alreadyEnrolled = await _dbContext.Enrollments.IgnoreQueryFilters()
                .AnyAsync(enrollment => enrollment.UserId == student.Id && enrollment.CourseId == course.Id, cancellationToken);
            if (!alreadyEnrolled)
            {
                await EnrollWithProgressAsync(student.Id, course, sampleEnrollment.CompletedLessonCount, cancellationToken);
            }
        }
    }

    private async Task EnrollWithProgressAsync(string studentId, Course course, int completedLessonCount,
        CancellationToken cancellationToken)
    {
        var lessonIds = await _dbContext.Lessons
            .Where(lesson => lesson.CourseId == course.Id)
            .OrderBy(lesson => lesson.OrderIndex)
            .Select(lesson => lesson.Id)
            .ToListAsync(cancellationToken);

        var completedLessonIds = lessonIds.Take(completedLessonCount).ToList();
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var isCourseCompleted = lessonIds.Count > 0 && completedLessonIds.Count == lessonIds.Count;

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        _dbContext.Enrollments.Add(new Enrollment
        {
            UserId = studentId,
            CourseId = course.Id,
            LastAccessedLessonId = completedLessonIds.Count == 0 ? null : completedLessonIds[^1],
            LastAccessedAt = completedLessonIds.Count == 0 ? null : now,
            CompletedAt = isCourseCompleted ? now : null
        });

        _dbContext.LessonProgresses.AddRange(completedLessonIds.Select(lessonId => new LessonProgress
        {
            UserId = studentId,
            CourseId = course.Id,
            LessonId = lessonId,
            CompletedAt = now
        }));

        course.EnrollmentCount += 1;
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
