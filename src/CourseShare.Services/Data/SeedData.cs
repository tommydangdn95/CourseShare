using System.Security.Cryptography;
using System.Text;
using CourseShare.Services.Consts;
using CourseShare.Services.Enums;
using CourseShare.Services.Models;
using CourseShare.Services.Models._Users;
using CourseShare.Services.Options;
using CourseShare.Services.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CourseShare.Services.Data;

public class SeedData
{
    private const string SampleVideoRelativePath = "videos/seed/sample.mp4";
    private const string SampleVideoFileName = "sample.mp4";
    private const string SampleVideoContentType = "video/mp4";
    private const int SampleVideoDurationSeconds = 10;
    private const string SampleThumbnailDirectory = "seed/thumbnails";
    private const string ThumbnailExtension = ".jpg";

    private readonly AppDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly SeedOptions _seedOptions;
    private readonly StorageOptions _storageOptions;
    private readonly ILogger<SeedData> _logger;

    public SeedData(AppDbContext dbContext, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager,
        IOptions<SeedOptions> seedOptions, IOptions<StorageOptions> storageOptions, ILogger<SeedData> logger)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _roleManager = roleManager;
        _seedOptions = seedOptions.Value;
        _storageOptions = storageOptions.Value;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        await _dbContext.Database.MigrateAsync();
        await SeedRolesAsync();
        await SeedUsersAsync();
        await SeedCategoriesAsync();
        await SeedCoursesAsync();
        await SeedEnrollmentsAsync();
    }

    private async Task SeedRolesAsync()
    {
        foreach (var role in RoleConst.All)
        {
            var roleExists = await _roleManager.RoleExistsAsync(role);
            if (roleExists)
            {
                continue;
            }

            var identityRole = new IdentityRole<Guid>(role)
            {
                Id = Guid.NewGuid()
            };
            await _roleManager.CreateAsync(identityRole);
        }
    }

    private async Task SeedUsersAsync()
    {
        if (string.IsNullOrWhiteSpace(_seedOptions.DefaultPassword))
        {
            throw new InvalidOperationException("Seed:DefaultPassword chưa được cấu hình trong User Secrets.");
        }

        foreach (var account in SeedAccounts.All)
        {
            var user = await _userManager.FindByEmailAsync(account.Email);
            if (user is null)
            {
                user = await CreateUserAsync(account);
            }

            var isInRole = await _userManager.IsInRoleAsync(user, account.Role);
            if (!isInRole)
            {
                await _userManager.AddToRoleAsync(user, account.Role);
            }

            if (account.IsLocked && !user.IsPermanentlyLocked)
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, ApplicationUser.PermanentLockoutEnd);
            }
        }
    }

    private async Task<ApplicationUser> CreateUserAsync(SeedAccount account)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = account.Email,
            Email = account.Email,
            EmailConfirmed = true,
            FullName = account.FullName,
            Bio = account.Biography,
            CreatedDate = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, _seedOptions.DefaultPassword);
        if (!result.Succeeded)
        {
            var descriptions = result.Errors.Select(error => error.Description);
            var errorDescriptions = string.Join("; ", descriptions);
            throw new InvalidOperationException($"Không tạo được tài khoản seed {account.Email}: {errorDescriptions}");
        }

        return user;
    }

    private async Task SeedCategoriesAsync()
    {
        for (var index = 0; index < SampleCatalog.Categories.Count; index++)
        {
            var sampleCategory = SampleCatalog.Categories[index];
            var slug = SlugGenerator.Generate(sampleCategory.Name, SlugGenerator.CategorySlugMaximumLength);
            var categoryExists = await _dbContext.Categories.IgnoreQueryFilters().AnyAsync(category => category.Slug == slug);
            if (categoryExists)
            {
                continue;
            }

            var category = new Category
            {
                Name = sampleCategory.Name,
                Slug = slug,
                Description = sampleCategory.Description,
                DisplayOrder = index + 1
            };
            category.MarkCreated(null);
            _dbContext.Categories.Add(category);
        }

        await _dbContext.SaveChangesAsync();
    }

    private async Task SeedCoursesAsync()
    {
        var categoryIdsByName = await _dbContext.Categories
            .ToDictionaryAsync(category => category.Name, category => category.Id);
        var videoSizeInBytes = GetSampleVideoSize();
        var firstPublishedDate = DateTime.UtcNow.AddDays(-SampleCatalog.Courses.Count);

        for (var courseIndex = 0; courseIndex < SampleCatalog.Courses.Count; courseIndex++)
        {
            var sampleCourse = SampleCatalog.Courses[courseIndex];
            var slug = SlugGenerator.Generate(sampleCourse.Title, SlugGenerator.CourseSlugMaximumLength);
            var existingCourse = await _dbContext.Courses.IgnoreQueryFilters()
                .FirstOrDefaultAsync(course => course.Slug == slug);

            if (existingCourse is not null)
            {
                await FillMissingThumbnailAsync(existingCourse);
                continue;
            }

            var instructor = await _userManager.FindByEmailAsync(sampleCourse.InstructorEmail);
            if (instructor is null)
            {
                throw new InvalidOperationException($"Chưa có tài khoản giảng viên seed {sampleCourse.InstructorEmail}.");
            }

            var categoryId = categoryIdsByName[sampleCourse.CategoryName];
            var publishedDate = firstPublishedDate.AddDays(courseIndex);
            var course = CreateCourse(sampleCourse, slug, categoryId, instructor.Id, publishedDate);
            var lessons = CreateLessons(sampleCourse, course.Id, videoSizeInBytes);
            _dbContext.Courses.Add(course);
            _dbContext.Lessons.AddRange(lessons);
            await _dbContext.SaveChangesAsync();
        }
    }

    private Course CreateCourse(SampleCourse sampleCourse, string slug, Guid categoryId, Guid instructorId, DateTime publishedDate)
    {
        var course = new Course
        {
            Title = sampleCourse.Title,
            Slug = slug,
            ShortDescription = sampleCourse.ShortDescription,
            Description = sampleCourse.Description,
            ThumbnailPath = EnsureThumbnail(slug),
            Level = sampleCourse.Level,
            Status = sampleCourse.Status,
            CategoryId = categoryId,
            InstructorId = instructorId,
            LessonCount = sampleCourse.Lessons.Count,
            TotalDurationSeconds = sampleCourse.Lessons.Count * SampleVideoDurationSeconds,
            PublishedDate = sampleCourse.Status == CourseStatus.Draft ? null : publishedDate
        };
        course.MarkCreated(instructorId);
        return course;
    }

    private static List<Lesson> CreateLessons(SampleCourse sampleCourse, Guid courseId, long videoSizeInBytes)
    {
        var lessons = new List<Lesson>();
        for (var lessonIndex = 0; lessonIndex < sampleCourse.Lessons.Count; lessonIndex++)
        {
            var sampleLesson = sampleCourse.Lessons[lessonIndex];
            var lesson = new Lesson
            {
                CourseId = courseId,
                Title = sampleLesson.Title,
                Content = sampleLesson.Content,
                VideoPath = SampleVideoRelativePath,
                VideoContentType = SampleVideoContentType,
                OriginalFileName = SampleVideoFileName,
                FileSizeBytes = videoSizeInBytes,
                DurationSeconds = SampleVideoDurationSeconds,
                OrderIndex = lessonIndex + 1,
                IsPreview = lessonIndex == 0
            };
            lesson.MarkCreated(null);
            lessons.Add(lesson);
        }

        return lessons;
    }

    private async Task FillMissingThumbnailAsync(Course course)
    {
        if (course.ThumbnailPath is not null)
        {
            return;
        }

        course.ThumbnailPath = EnsureThumbnail(course.Slug);
        if (course.ThumbnailPath is not null)
        {
            await _dbContext.SaveChangesAsync();
        }
    }

    private async Task SeedEnrollmentsAsync()
    {
        foreach (var sampleEnrollment in SampleCatalog.Enrollments)
        {
            var student = await _userManager.FindByEmailAsync(sampleEnrollment.StudentEmail);
            var slug = SlugGenerator.Generate(sampleEnrollment.CourseTitle, SlugGenerator.CourseSlugMaximumLength);
            var course = await _dbContext.Courses.FirstOrDefaultAsync(existing => existing.Slug == slug);
            if (student is null || course is null)
            {
                continue;
            }

            var alreadyEnrolled = await _dbContext.Enrollments.IgnoreQueryFilters()
                .AnyAsync(enrollment => enrollment.UserId == student.Id && enrollment.CourseId == course.Id);
            if (!alreadyEnrolled)
            {
                await EnrollWithProgressAsync(student.Id, course, sampleEnrollment.CompletedLessonCount);
            }
        }
    }

    private async Task EnrollWithProgressAsync(Guid studentId, Course course, int completedLessonCount)
    {
        var lessonIds = await _dbContext.Lessons
            .Where(lesson => lesson.CourseId == course.Id)
            .OrderBy(lesson => lesson.OrderIndex)
            .Select(lesson => lesson.Id)
            .ToListAsync();

        var completedLessonIds = lessonIds.Take(completedLessonCount).ToList();
        var now = DateTime.UtcNow;
        var isCourseCompleted = lessonIds.Count > 0 && completedLessonIds.Count == lessonIds.Count;

        var enrollment = new Enrollment
        {
            UserId = studentId,
            CourseId = course.Id,
            LastAccessedLessonId = completedLessonIds.Count == 0 ? null : completedLessonIds[^1],
            LastAccessedDate = completedLessonIds.Count == 0 ? null : now,
            CompletedDate = isCourseCompleted ? now : null
        };
        enrollment.MarkCreated(studentId);
        _dbContext.Enrollments.Add(enrollment);

        foreach (var lessonId in completedLessonIds)
        {
            var progress = new LessonProgress
            {
                UserId = studentId,
                CourseId = course.Id,
                LessonId = lessonId,
                CompletedDate = now
            };
            progress.MarkCreated(studentId);
            _dbContext.LessonProgresses.Add(progress);
        }

        course.EnrollmentCount += 1;
        await _dbContext.SaveChangesAsync();
    }

    private long GetSampleVideoSize()
    {
        var file = new FileInfo(ToPhysicalPath(SampleVideoRelativePath));
        if (file.Exists)
        {
            return file.Length;
        }

        _logger.LogWarning("Không tìm thấy video mẫu {Path}. Các bài giảng seed sẽ không phát được video.", file.FullName);
        return 0;
    }

    private string? EnsureThumbnail(string courseSlug)
    {
        var sourcePath = ToPhysicalPath($"{SampleThumbnailDirectory}/{courseSlug}{ThumbnailExtension}");
        if (!File.Exists(sourcePath))
        {
            return null;
        }

        var relativePath = $"{UploadConst.ImageDirectory}/{StableFileNameFor(courseSlug)}{ThumbnailExtension}";
        var targetPath = ToPhysicalPath(relativePath);
        if (!File.Exists(targetPath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
            File.Copy(sourcePath, targetPath);
        }

        return relativePath;
    }

    private string ToPhysicalPath(string relativePath)
    {
        return Path.Combine(_storageOptions.RootPath, relativePath.Replace('/', Path.DirectorySeparatorChar));
    }

    private static string StableFileNameFor(string courseSlug)
    {
        return Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(courseSlug))).ToLowerInvariant();
    }
}
