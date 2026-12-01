using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Media;
using Microsoft.AspNetCore.Http;

namespace CourseShare.Services.Applications;

public interface IUploadService
{
    int MaximumImageSizeInMegabytes { get; }
    int MaximumVideoSizeInMegabytes { get; }

    Task<IResultData<StoredFile>> SaveImageAsync(IFormFile file, string fieldName, CancellationToken cancellationToken);

    Task<IResultData<StoredFile>> SaveVideoAsync(IFormFile file, string fieldName, CancellationToken cancellationToken);
}
