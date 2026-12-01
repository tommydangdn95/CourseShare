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

    public async Task<IResultData<MediaFile>> GetLessonVideoAsync(Guid lessonId, Guid? userId, bool isAdmin,
        CancellationToken cancellationToken)
    {
        var lesson = await _lessonRepository.GetByIdAsync(lessonId, cancellationToken);
        var course = lesson is null ? null : await _courseRepository.GetByIdAsync(lesson.CourseId, cancellationToken);
        if (lesson is null || course is null)
        {
            return ResultData<MediaFile>.From(Result.NotFound(VideoNotFoundMessage));
        }

        var canManage = isAdmin || course.InstructorId == userId;
        if (!canManage && course.Status != CourseStatus.Published)
        {
            return ResultData<MediaFile>.From(Result.NotFound(VideoNotFoundMessage));
        }

        var canWatch = canManage || lesson.IsPreview ||
            (userId.HasValue && await _enrollmentRepository.ExistsAsync(userId.Value, course.Id, cancellationToken));
        if (!canWatch)
        {
            return ResultData<MediaFile>.From(Result.Forbidden("Bạn cần đăng ký khóa học để xem video này."));
        }

        var physicalPath = _fileStorageRepository.FindPhysicalPath(lesson.VideoPath);
        return physicalPath is null
            ? ResultData<MediaFile>.From(Result.NotFound(VideoNotFoundMessage))
            : ResultData<MediaFile>.SuccessData(new MediaFile(physicalPath, lesson.VideoContentType));
    }

    public async Task<IResultData<MediaFile>> GetThumbnailAsync(Guid courseId, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetByIdAsync(courseId, cancellationToken);
        return FindImage(course?.ThumbnailPath);
    }

    public async Task<IResultData<MediaFile>> GetAvatarAsync(Guid userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await _userRepository.FindByIdAsync(userId);
        return FindImage(user?.AvatarPath);
    }

    private IResultData<MediaFile> FindImage(string? relativePath)
    {
        var imageKind = relativePath is null ? null : FileKind.FindByExtension(FileKind.Images, relativePath);
        var physicalPath = imageKind is null ? null : _fileStorageRepository.FindPhysicalPath(relativePath!);

        return physicalPath is null
            ? ResultData<MediaFile>.From(Result.NotFound(ImageNotFoundMessage))
            : ResultData<MediaFile>.SuccessData(new MediaFile(physicalPath, imageKind!.ContentType));
    }
}
