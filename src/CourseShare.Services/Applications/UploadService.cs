using CourseShare.Services.Consts;
using CourseShare.Services.Dtos;
using CourseShare.Services.Dtos.ApplicationDtos._Media;
using CourseShare.Services.Options;
using CourseShare.Services.Repositories;
using CourseShare.Services.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace CourseShare.Services.Applications;

public class UploadService : IUploadService
{
    private readonly IFileStorageRepository _fileStorageRepository;
    private readonly StorageOptions _options;

    public UploadService(IFileStorageRepository fileStorageRepository, IOptions<StorageOptions> options)
    {
        _fileStorageRepository = fileStorageRepository;
        _options = options.Value;
    }

    public int MaximumImageSizeInMegabytes => _options.MaximumImageSizeInMegabytes;
    public int MaximumVideoSizeInMegabytes => _options.MaximumVideoSizeInMegabytes;

    public Task<IResultData<StoredFile>> SaveImageAsync(IFormFile file, string fieldName, CancellationToken cancellationToken)
    {
        var rules = new UploadRules(FileKind.Images, _options.MaximumImageSizeInBytes, fieldName,
            "Chỉ hỗ trợ ảnh JPG, PNG hoặc WebP.",
            $"Ảnh vượt quá {_options.MaximumImageSizeInMegabytes}MB.",
            "File không phải ảnh JPG, PNG hoặc WebP hợp lệ.");

        return SaveAsync(file, UploadConst.ImageDirectory, rules, cancellationToken);
    }

    public Task<IResultData<StoredFile>> SaveVideoAsync(IFormFile file, string fieldName, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var directory = $"{UploadConst.VideoDirectory}/{now:yyyy}/{now:MM}";
        var rules = new UploadRules(FileKind.Videos, _options.MaximumVideoSizeInBytes, fieldName,
            "Chỉ hỗ trợ video MP4 hoặc WebM.",
            $"Video vượt quá {_options.MaximumVideoSizeInMegabytes}MB.",
            "File không phải video MP4 hoặc WebM hợp lệ.");

        return SaveAsync(file, directory, rules, cancellationToken);
    }

    private async Task<IResultData<StoredFile>> SaveAsync(IFormFile file, string relativeDirectory, UploadRules rules,
        CancellationToken cancellationToken)
    {
        var fileKind = FileKind.FindByExtension(rules.AllowedKinds, file.FileName);
        if (fileKind is null)
        {
            return ResultData<StoredFile>.From(Result.InvalidField(rules.FieldName, rules.UnsupportedTypeMessage));
        }

        if (file.Length <= 0)
        {
            return ResultData<StoredFile>.From(Result.InvalidField(rules.FieldName, "File rỗng."));
        }

        if (file.Length > rules.MaximumSizeInBytes)
        {
            return ResultData<StoredFile>.From(Result.InvalidField(rules.FieldName, rules.TooLargeMessage));
        }

        await using var content = file.OpenReadStream();
        var header = await ReadHeaderAsync(content, cancellationToken);
        if (!fileKind.MatchesSignature(header))
        {
            return ResultData<StoredFile>.From(Result.InvalidField(rules.FieldName, rules.InvalidContentMessage));
        }

        var relativePath = await _fileStorageRepository.SaveAsync(content, relativeDirectory, fileKind.Extension, cancellationToken);
        var storedFile = new StoredFile(relativePath, fileKind.ContentType, file.Length, Path.GetFileName(file.FileName));
        return ResultData<StoredFile>.SuccessData(storedFile);
    }

    private static async Task<byte[]> ReadHeaderAsync(Stream content, CancellationToken cancellationToken)
    {
        var header = new byte[FileSignatures.HeaderLength];
        var bytesRead = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, cancellationToken);
        content.Position = 0;
        return header[..bytesRead];
    }

    private sealed record UploadRules(
        IReadOnlyList<FileKind> AllowedKinds,
        long MaximumSizeInBytes,
        string FieldName,
        string UnsupportedTypeMessage,
        string TooLargeMessage,
        string InvalidContentMessage);
}
