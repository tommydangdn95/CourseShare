using CourseShare.Service.Common;
using CourseShare.Service.Storage;

namespace CourseShare.Service.Interfaces;

public interface IFileStorageService
{
    Task<Result<StoredFile>> SaveVideoAsync(FileUpload upload, string fieldName, CancellationToken cancellationToken);

    Task<Result<StoredFile>> SaveImageAsync(FileUpload upload, string fieldName, CancellationToken cancellationToken);

    string? FindPhysicalPath(string relativePath);
}
