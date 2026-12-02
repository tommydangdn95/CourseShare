using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Media;
using CourseShare.Services.Enums;
using CourseShare.Services.Repositories;
using CourseShare.Services.Utils;

namespace CourseShare.Services.Applications;

public class MediaService : IMediaService
{
    private const string VideoNotFoundMessage = "Không tìm thấy video.";
    private const string ImageNotFoundMessage = "Không tìm thấy ảnh.";

    private readonly ILessonRepository _lessonRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IUserRepository _userRepository;
    private readonly IFileStorageRepository _fileStorageRepository;

    public MediaService(ILessonRepository lessonRepository, ICourseRepository courseRepository,
        IEnrollmentRepository enrollmentRepository, IUserRepository userRepository, IFileStorageRepository fileStorageRepository)
    {
        _lessonRepository = lessonRepository;
        _courseRepository = courseRepository;
        _enrollmentRepository = enrollmentRepository;
        _userRepository = userRepository;
        _fileStorageRepository = fileStorageRepository;
    }

    public async Task<IResultData<MediaFile>> GetLessonVideoAsync(Guid lessonId, Guid? userId, bool isAdmin)
    {
        var lesson = await _lessonRepository.GetByIdAsync(lessonId);
        if (lesson is null)
        {
            return ResultData<MediaFile>.NotFound(VideoNotFoundMessage);
        }

        var course = await _courseRepository.GetByIdAsync(lesson.CourseId);
        if (course is null)
        {
            return ResultData<MediaFile>.NotFound(VideoNotFoundMessage);
        }

        var canManage = isAdmin || course.InstructorId == userId;
        if (!canManage && course.Status != CourseStatus.Published)
        {
            return ResultData<MediaFile>.NotFound(VideoNotFoundMessage);
        }

        var canWatch = await CanWatchAsync(lesson.IsPreview, canManage, userId, course.Id);
        if (!canWatch)
        {
            return ResultData<MediaFile>.Forbidden("Bạn cần đăng ký khóa học để xem video này.");
        }

        var physicalPath = _fileStorageRepository.FindPhysicalPath(lesson.VideoPath);
        if (physicalPath is null)
        {
            return ResultData<MediaFile>.NotFound(VideoNotFoundMessage);
        }

        var mediaFile = new MediaFile(physicalPath, lesson.VideoContentType);
        return ResultData<MediaFile>.SuccessData(mediaFile);
    }

    public async Task<IResultData<MediaFile>> GetThumbnailAsync(Guid courseId)
    {
        var course = await _courseRepository.GetByIdAsync(courseId);
        return FindImage(course?.ThumbnailPath);
    }

    public async Task<IResultData<MediaFile>> GetAvatarAsync(Guid userId)
    {
        var user = await _userRepository.FindByIdAsync(userId);
        return FindImage(user?.AvatarPath);
    }

    private async Task<bool> CanWatchAsync(bool isPreview, bool canManage, Guid? userId, Guid courseId)
    {
        if (canManage || isPreview)
        {
            return true;
        }

        if (!userId.HasValue)
        {
            return false;
        }

        return await _enrollmentRepository.ExistsAsync(userId.Value, courseId);
    }

    private IResultData<MediaFile> FindImage(string? relativePath)
    {
        if (relativePath is null)
        {
            return ResultData<MediaFile>.NotFound(ImageNotFoundMessage);
        }

        var imageKind = FileKind.FindByExtension(FileKind.Images, relativePath);
        if (imageKind is null)
        {
            return ResultData<MediaFile>.NotFound(ImageNotFoundMessage);
        }

        var physicalPath = _fileStorageRepository.FindPhysicalPath(relativePath);
        if (physicalPath is null)
        {
            return ResultData<MediaFile>.NotFound(ImageNotFoundMessage);
        }

        var mediaFile = new MediaFile(physicalPath, imageKind.ContentType);
        return ResultData<MediaFile>.SuccessData(mediaFile);
    }
}
