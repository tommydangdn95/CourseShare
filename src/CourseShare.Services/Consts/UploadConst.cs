namespace CourseShare.Services.Consts;

public static class UploadConst
{
    public const string ImageDirectory = "images";
    public const string VideoDirectory = "videos";
    public const long BytesPerMegabyte = 1024L * 1024L;
    public const long MaximumVideoRequestBytes = 524_288_000;
    public const int MaximumDurationSeconds = 86_400;
    public const string AcceptedImageTypes = "image/jpeg,image/png,image/webp";
    public const string AcceptedVideoTypes = "video/mp4,video/webm";
}
