using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Media;

namespace CourseShare.Services.Applications;

public interface IMediaService
{
    Task<IResultData<MediaFile>> GetLessonVideoAsync(Guid lessonId, Guid? userId, bool isAdmin, CancellationToken cancellationToken);
    Task<IResultData<MediaFile>> GetThumbnailAsync(Guid courseId, CancellationToken cancellationToken);
    Task<IResultData<MediaFile>> GetAvatarAsync(Guid userId, CancellationToken cancellationToken);
}
