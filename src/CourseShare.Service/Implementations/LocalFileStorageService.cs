using CourseShare.Service.Common;
using CourseShare.Service.Interfaces;
using CourseShare.Service.Options;
using CourseShare.Service.Storage;
using Microsoft.Extensions.Options;

namespace CourseShare.Service.Implementations;

public sealed class LocalFileStorageService : IFileStorageService
{
    private const string VideoDirectory = "videos";
    private const string ImageDirectory = "images";

    private readonly StorageOptions _options;
    private readonly TimeProvider _timeProvider;

    public LocalFileStorageService(IOptions<StorageOptions> options, TimeProvider timeProvider)
    {
        _options = options.Value;
        _timeProvider = timeProvider;
    }

    public Task<Result<StoredFile>> SaveVideoAsync(FileUpload upload, string fieldName, CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();
        var directory = $"{VideoDirectory}/{now:yyyy}/{now:MM}";
        var rules = new UploadRules(FileKind.Videos, _options.MaximumVideoSizeInBytes, fieldName,
            "Chỉ hỗ trợ video MP4 hoặc WebM.",
            $"Video vượt quá {_options.MaximumVideoSizeInMegabytes}MB.",
            "File không phải video MP4 hoặc WebM hợp lệ.");

        return SaveAsync(upload, directory, rules, cancellationToken);
    }

    public Task<Result<StoredFile>> SaveImageAsync(FileUpload upload, string fieldName, CancellationToken cancellationToken)
    {
        var rules = new UploadRules(FileKind.Images, _options.MaximumImageSizeInBytes, fieldName,
            "Chỉ hỗ trợ ảnh JPG, PNG hoặc WebP.",
            $"Ảnh vượt quá {_options.MaximumImageSizeInMegabytes}MB.",
            "File không phải ảnh JPG, PNG hoặc WebP hợp lệ.");

        return SaveAsync(upload, ImageDirectory, rules, cancellationToken);
    }

    public string? FindPhysicalPath(string relativePath)
    {
        var rootPath = Path.GetFullPath(_options.RootPath);
        var physicalPath = Path.GetFullPath(Path.Combine(rootPath, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        var isInsideRoot = physicalPath.StartsWith(rootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

        return isInsideRoot && File.Exists(physicalPath) ? physicalPath : null;
    }

    private async Task<Result<StoredFile>> SaveAsync(FileUpload upload, string relativeDirectory, UploadRules rules,
        CancellationToken cancellationToken)
    {
        var fileKind = FileKind.FindByExtension(rules.AllowedKinds, upload.FileName);
        if (fileKind is null)
        {
            return Result<StoredFile>.From(Result.InvalidField(rules.FieldName, rules.UnsupportedTypeMessage));
        }

        if (upload.LengthInBytes <= 0 || upload.LengthInBytes > rules.MaximumSizeInBytes)
        {
            var message = upload.LengthInBytes <= 0 ? "File rỗng." : rules.TooLargeMessage;
            return Result<StoredFile>.From(Result.InvalidField(rules.FieldName, message));
        }

        var header = await ReadHeaderAsync(upload.Content, cancellationToken);
        if (!fileKind.MatchesSignature(header))
        {
            return Result<StoredFile>.From(Result.InvalidField(rules.FieldName, rules.InvalidContentMessage));
        }

        var relativePath = $"{relativeDirectory}/{Guid.NewGuid():N}{fileKind.Extension.ToLowerInvariant()}";
        await WriteFileAsync(upload.Content, relativePath, cancellationToken);

        var originalFileName = Path.GetFileName(upload.FileName);
        return Result<StoredFile>.Success(new StoredFile(relativePath, fileKind.ContentType, upload.LengthInBytes, originalFileName));
    }

    private static async Task<byte[]> ReadHeaderAsync(Stream content, CancellationToken cancellationToken)
    {
        var header = new byte[FileSignatures.HeaderLength];
        var bytesRead = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, cancellationToken);
        content.Position = 0;
        return header[..bytesRead];
    }

    private async Task WriteFileAsync(Stream content, string relativePath, CancellationToken cancellationToken)
    {
        var physicalPath = Path.Combine(Path.GetFullPath(_options.RootPath), relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(physicalPath)!);

        await using var fileStream = new FileStream(physicalPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            bufferSize: 81920, useAsync: true);
        await content.CopyToAsync(fileStream, cancellationToken);
    }

    private sealed record UploadRules(
        IReadOnlyList<FileKind> AllowedKinds,
        long MaximumSizeInBytes,
        string FieldName,
        string UnsupportedTypeMessage,
        string TooLargeMessage,
        string InvalidContentMessage);
}
