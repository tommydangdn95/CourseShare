namespace CourseShare.Service.Options;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    private const long BytesPerMegabyte = 1024L * 1024L;

    public string RootPath { get; set; } = "uploads";
    public int MaximumVideoSizeInMegabytes { get; set; } = 500;
    public int MaximumImageSizeInMegabytes { get; set; } = 2;

    public long MaximumVideoSizeInBytes => MaximumVideoSizeInMegabytes * BytesPerMegabyte;
    public long MaximumImageSizeInBytes => MaximumImageSizeInMegabytes * BytesPerMegabyte;
}
