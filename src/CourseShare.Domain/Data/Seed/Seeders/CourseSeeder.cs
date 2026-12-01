using CourseShare.Domain.Common;
using CourseShare.Domain.Entities;
using CourseShare.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Domain.Data.Seed.Seeders;

public sealed class CourseSeeder : IDataSeeder
{
    public const int SlugMaximumLength = 220;

    private readonly AppDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SampleVideoFile _sampleVideoFile;
    private readonly SampleThumbnails _sampleThumbnails;
    private readonly TimeProvider _timeProvider;

    public CourseSeeder(AppDbContext dbContext, UserManager<ApplicationUser> userManager,
        SampleVideoFile sampleVideoFile, SampleThumbnails sampleThumbnails, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _sampleVideoFile = sampleVideoFile;
        _sampleThumbnails = sampleThumbnails;
        _timeProvider = timeProvider;
    }

    public int Order => 4;

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var categoryIdsByName = await _dbContext.Categories
            .ToDictionaryAsync(category => category.Name, category => category.Id, cancellationToken);
        var videoSizeInBytes = _sampleVideoFile.GetSizeInBytes();
        var firstPublishedAt = _timeProvider.GetUtcNow().UtcDateTime.AddDays(-SampleCatalog.Courses.Count);

        for (var courseIndex = 0; courseIndex < SampleCatalog.Courses.Count; courseIndex++)
        {
            var sampleCourse = SampleCatalog.Courses[courseIndex];
            var slug = SlugGenerator.Generate(sampleCourse.Title, SlugMaximumLength);
            var existingCourse = await _dbContext.Courses.IgnoreQueryFilters()
                .FirstOrDefaultAsync(course => course.Slug == slug, cancellationToken);

            if (existingCourse is not null)
            {
                await FillMissingThumbnailAsync(existingCourse, cancellationToken);
                continue;
            }

            var instructor = await _userManager.FindByEmailAsync(sampleCourse.InstructorEmail)
                ?? throw new InvalidOperationException($"Chưa có tài khoản giảng viên seed {sampleCourse.InstructorEmail}.");
            var publishedAt = firstPublishedAt.AddDays(courseIndex);

            await CreateCourseWithLessonsAsync(sampleCourse, slug, categoryIdsByName[sampleCourse.CategoryName],
                instructor.Id, publishedAt, videoSizeInBytes, cancellationToken);
        }
    }

    private async Task FillMissingThumbnailAsync(Course course, CancellationToken cancellationToken)
    {
        if (course.ThumbnailPath is not null)
        {
            return;
        }

        course.ThumbnailPath = _sampleThumbnails.EnsureThumbnail(course.Slug);
        if (course.ThumbnailPath is not null)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task CreateCourseWithLessonsAsync(SampleCourse sampleCourse, string slug, int categoryId, string instructorId,
        DateTime publishedAt, long videoSizeInBytes, CancellationToken cancellationToken)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var course = new Course
        {
            Title = sampleCourse.Title,
            Slug = slug,
            ShortDescription = sampleCourse.ShortDescription,
            Description = sampleCourse.Description,
            ThumbnailPath = _sampleThumbnails.EnsureThumbnail(slug),
            Level = sampleCourse.Level,
            Status = sampleCourse.Status,
            CategoryId = categoryId,
            InstructorId = instructorId,
            LessonCount = sampleCourse.Lessons.Count,
            TotalDurationSeconds = sampleCourse.Lessons.Count * SampleVideoFile.DurationSeconds,
            PublishedAt = sampleCourse.Status == CourseStatus.Draft ? null : publishedAt
        };
        _dbContext.Courses.Add(course);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _dbContext.Lessons.AddRange(CreateLessons(sampleCourse, course.Id, videoSizeInBytes));
        await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    private static IEnumerable<Lesson> CreateLessons(SampleCourse sampleCourse, int courseId, long videoSizeInBytes) =>
        sampleCourse.Lessons.Select((sampleLesson, lessonIndex) => new Lesson
        {
            CourseId = courseId,
            Title = sampleLesson.Title,
            Content = sampleLesson.Content,
            VideoPath = SampleVideoFile.RelativePath,
            VideoContentType = SampleVideoFile.ContentType,
            OriginalFileName = SampleVideoFile.OriginalFileName,
            FileSizeBytes = videoSizeInBytes,
            DurationSeconds = SampleVideoFile.DurationSeconds,
            OrderIndex = lessonIndex + 1,
            IsPreview = lessonIndex == 0
        });
}
