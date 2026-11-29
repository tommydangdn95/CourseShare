using CourseShare.Service.Common;
using CourseShare.Service.Dtos.Media;

namespace CourseShare.Service.Interfaces;

public interface IMediaService
{
    Task<Result<MediaFile>> GetLessonVideoAsync(int lessonId, CancellationToken cancellationToken);

    Result<MediaFile> GetImage(string fileName);
}
