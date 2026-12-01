using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace CourseShare.Domain.Data.Seed;

public sealed class SampleThumbnails
{
    private const string SourceDirectory = "seed/thumbnails";
    private const string ImageDirectory = "images";
    private const string ImageExtension = ".jpg";

    private readonly SeedOptions _options;

    public SampleThumbnails(IOptions<SeedOptions> options)
    {
        _options = options.Value;
    }

    public string? EnsureThumbnail(string courseSlug)
    {
        var sourcePath = ToPhysicalPath($"{SourceDirectory}/{courseSlug}{ImageExtension}");
        if (!File.Exists(sourcePath))
        {
            return null;
        }

        var relativePath = $"{ImageDirectory}/{StableFileNameFor(courseSlug)}{ImageExtension}";
        var targetPath = ToPhysicalPath(relativePath);
        if (!File.Exists(targetPath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
            File.Copy(sourcePath, targetPath);
        }

        return relativePath;
    }

    private string ToPhysicalPath(string relativePath) =>
        Path.Combine(_options.StorageRootPath, relativePath.Replace('/', Path.DirectorySeparatorChar));

    private static string StableFileNameFor(string courseSlug) =>
        Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(courseSlug))).ToLowerInvariant();
}
