using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CourseShare.Domain.Data.Seed;

public sealed class SampleVideoFile
{
    public const string RelativePath = "videos/seed/sample.mp4";
    public const string OriginalFileName = "sample.mp4";
    public const string ContentType = "video/mp4";
    public const int DurationSeconds = 10;

    private readonly SeedOptions _options;
    private readonly ILogger<SampleVideoFile> _logger;

    public SampleVideoFile(IOptions<SeedOptions> options, ILogger<SampleVideoFile> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public long GetSizeInBytes()
    {
        var relativeSystemPath = RelativePath.Replace('/', Path.DirectorySeparatorChar);
        var file = new FileInfo(Path.Combine(_options.StorageRootPath, relativeSystemPath));

        if (file.Exists)
        {
            return file.Length;
        }

        _logger.LogWarning("Không tìm thấy video mẫu {Path}. Các bài giảng seed sẽ không phát được video.", file.FullName);
        return 0;
    }
}
