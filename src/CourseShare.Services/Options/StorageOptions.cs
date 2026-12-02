using CourseShare.Services.Consts;

namespace CourseShare.Services.Options;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string RootPath { get; set; } = "uploads";
    public int MaximumVideoSizeInMegabytes { get; set; } = 500;
    public int MaximumImageSizeInMegabytes { get; set; } = 2;

    public long MaximumVideoSizeInBytes
    {
        get
        {
            return MaximumVideoSizeInMegabytes * UploadConst.BytesPerMegabyte;
        }
    }

    public long MaximumImageSizeInBytes
    {
        get
        {
            return MaximumImageSizeInMegabytes * UploadConst.BytesPerMegabyte;
        }
    }
}
