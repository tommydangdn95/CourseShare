using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Media;

namespace CourseShare.Services.Applications;

public interface IMediaService
{
    Task<IResultData<MediaFile>> GetLessonVideoAsync(Guid lessonId, Guid? userId, bool isAdmin);
    Task<IResultData<MediaFile>> GetThumbnailAsync(Guid courseId);
    Task<IResultData<MediaFile>> GetAvatarAsync(Guid userId);
}
