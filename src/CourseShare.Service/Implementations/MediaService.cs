using System.Text.RegularExpressions;
using CourseShare.Domain.Data;
using CourseShare.Domain.Enums;
using CourseShare.Service.Access;
using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Media;
using CourseShare.Service.Interfaces;
using CourseShare.Service.Storage;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Service.Implementations;

public sealed partial class MediaService : IMediaService
{
    private const string ImageDirectory = "images";
    private const string VideoNotFoundMessage = "Không tìm thấy video.";

    private readonly AppDbContext _dbContext;
    private readonly ICurrentUser _currentUser;
    private readonly CourseAccessPolicy _accessPolicy;
    private readonly IFileStorageService _fileStorage;

    public MediaService(AppDbContext dbContext, ICurrentUser currentUser, CourseAccessPolicy accessPolicy,
        IFileStorageService fileStorage)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _accessPolicy = accessPolicy;
        _fileStorage = fileStorage;
    }

    public async Task<Result<MediaFile>> GetLessonVideoAsync(int lessonId, CancellationToken cancellationToken)
    {
        var video = await (
                from lesson in _dbContext.Lessons.AsNoTracking()
                where lesson.Id == lessonId
                join course in _dbContext.Courses on lesson.CourseId equals course.Id
                select new
                {
                    lesson.VideoPath,
                    lesson.VideoContentType,
                    lesson.IsPreview,
                    CourseId = course.Id,
                    course.Status,
                    course.InstructorId
                })
            .FirstOrDefaultAsync(cancellationToken);

        if (video is null)
        {
            return Result<MediaFile>.From(Result.NotFound(VideoNotFoundMessage));
        }

        var access = await CheckVideoAccessAsync(video.CourseId, video.Status, video.InstructorId, video.IsPreview, cancellationToken);
        if (!access.Succeeded)
        {
            return Result<MediaFile>.From(access);
        }

        var physicalPath = _fileStorage.FindPhysicalPath(video.VideoPath);
        return physicalPath is null
            ? Result<MediaFile>.From(Result.NotFound(VideoNotFoundMessage))
            : Result<MediaFile>.Success(new MediaFile(physicalPath, video.VideoContentType));
    }

    public Result<MediaFile> GetImage(string fileName)
    {
        var imageKind = StoredImageFileName().IsMatch(fileName) ? FileKind.FindByExtension(FileKind.Images, fileName) : null;
        var physicalPath = imageKind is null ? null : _fileStorage.FindPhysicalPath($"{ImageDirectory}/{fileName}");

        return physicalPath is null
            ? Result<MediaFile>.From(Result.NotFound("Không tìm thấy ảnh."))
            : Result<MediaFile>.Success(new MediaFile(physicalPath, imageKind!.ContentType));
    }

    private async Task<Result> CheckVideoAccessAsync(int courseId, CourseStatus status, string instructorId, bool isPreview,
        CancellationToken cancellationToken)
    {
        if (_accessPolicy.CanManage(instructorId))
        {
            return Result.Success();
        }

        if (status != CourseStatus.Published)
        {
            return Result.NotFound(VideoNotFoundMessage);
        }

        if (isPreview)
        {
            return Result.Success();
        }

        var userId = _currentUser.UserId;
        var isEnrolled = userId is not null && await _dbContext.Enrollments
            .AnyAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId, cancellationToken);

        return isEnrolled ? Result.Success() : Result.Forbidden("Bạn cần đăng ký khóa học để xem video này.");
    }

    [GeneratedRegex("^[a-f0-9]{32}\\.(jpg|jpeg|png|webp)$")]
    private static partial Regex StoredImageFileName();
}
