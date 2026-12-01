using CourseShare.Services.Options;
using Microsoft.Extensions.Options;

namespace CourseShare.Services.Repositories;

public class FileStorageRepository : IFileStorageRepository
{
    private const int CopyBufferSize = 81920;

    private readonly StorageOptions _options;

    public FileStorageRepository(IOptions<StorageOptions> options)
    {
        _options = options.Value;
    }

    public async Task<string> SaveAsync(Stream content, string relativeDirectory, string extension, CancellationToken cancellationToken)
    {
        var relativePath = $"{relativeDirectory}/{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var physicalPath = ToPhysicalPath(relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(physicalPath)!);

        await using var fileStream = new FileStream(physicalPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            CopyBufferSize, useAsync: true);
        await content.CopyToAsync(fileStream, cancellationToken);

        return relativePath;
    }

    public string? FindPhysicalPath(string relativePath)
    {
        var rootPath = Path.GetFullPath(_options.RootPath);
        var physicalPath = ToPhysicalPath(relativePath);
        var isInsideRoot = physicalPath.StartsWith(rootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

        return isInsideRoot && File.Exists(physicalPath) ? physicalPath : null;
    }

    private string ToPhysicalPath(string relativePath) =>
        Path.GetFullPath(Path.Combine(_options.RootPath, relativePath.Replace('/', Path.DirectorySeparatorChar)));
}
