using CourseShare.Domain.Common;
using CourseShare.Domain.Entities;
using CourseShare.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Domain.Data.Seed.Seeders;

public sealed class CourseSeeder : IDataSeeder
{
    private const int SlugMaximumLength = 220;

    private readonly AppDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SampleVideoFile _sampleVideoFile;
    private readonly TimeProvider _timeProvider;

    public CourseSeeder(AppDbContext dbContext, UserManager<ApplicationUser> userManager,
        SampleVideoFile sampleVideoFile, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _sampleVideoFile = sampleVideoFile;
        _timeProvider = timeProvider;
    }

    public int Order => 4;

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await _dbContext.Courses.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            return;
        }

        var instructor = await _userManager.FindByEmailAsync(SeedAccounts.InstructorEmail)
            ?? throw new InvalidOperationException("Chưa có tài khoản giảng viên seed.");
        var categoryIdsByName = await _dbContext.Categories
            .ToDictionaryAsync(category => category.Name, category => category.Id, cancellationToken);
        var videoSizeInBytes = _sampleVideoFile.GetSizeInBytes();
        var firstPublishedAt = _timeProvider.GetUtcNow().UtcDateTime.AddDays(-SampleCatalog.Courses.Count);

        for (var courseIndex = 0; courseIndex < SampleCatalog.Courses.Count; courseIndex++)
        {
            var sampleCourse = SampleCatalog.Courses[courseIndex];
            var publishedAt = firstPublishedAt.AddDays(courseIndex);

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            var course = CreateCourse(sampleCourse, categoryIdsByName[sampleCourse.CategoryName], instructor.Id, publishedAt);
            _dbContext.Courses.Add(course);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _dbContext.Lessons.AddRange(CreateLessons(sampleCourse, course.Id, videoSizeInBytes));
            await _dbContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
    }

    private static Course CreateCourse(SampleCourse sampleCourse, int categoryId, string instructorId, DateTime publishedAt) =>
        new()
        {
            Title = sampleCourse.Title,
            Slug = SlugGenerator.Generate(sampleCourse.Title, SlugMaximumLength),
            ShortDescription = sampleCourse.ShortDescription,
            Description = sampleCourse.Description,
            Level = sampleCourse.Level,
            Status = CourseStatus.Published,
            CategoryId = categoryId,
            InstructorId = instructorId,
            LessonCount = sampleCourse.LessonTitles.Count,
            TotalDurationSeconds = sampleCourse.LessonTitles.Count * SampleVideoFile.DurationSeconds,
            PublishedAt = publishedAt
        };

    private static IEnumerable<Lesson> CreateLessons(SampleCourse sampleCourse, int courseId, long videoSizeInBytes) =>
        sampleCourse.LessonTitles.Select((lessonTitle, lessonIndex) => new Lesson
        {
            CourseId = courseId,
            Title = lessonTitle,
            Content = $"Ghi chú bài {lessonIndex + 1}: {lessonTitle}.",
            VideoPath = SampleVideoFile.RelativePath,
            VideoContentType = SampleVideoFile.ContentType,
            OriginalFileName = SampleVideoFile.OriginalFileName,
            FileSizeBytes = videoSizeInBytes,
            DurationSeconds = SampleVideoFile.DurationSeconds,
            OrderIndex = lessonIndex + 1,
            IsPreview = lessonIndex == 0
        });
}
