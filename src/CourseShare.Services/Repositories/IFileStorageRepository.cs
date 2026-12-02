namespace CourseShare.Services.Repositories;

public interface IFileStorageRepository
{
    Task<string> SaveAsync(Stream content, string relativeDirectory, string extension);
    string? FindPhysicalPath(string relativePath);
}
