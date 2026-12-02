namespace CourseShare.Services.Utils;

public static class MediaUrls
{
    private const int VersionLength = 8;

    public static string? ForThumbnail(Guid courseId, string? thumbnailPath)
    {
        return string.IsNullOrEmpty(thumbnailPath) ? null : $"/media/thumbnail/{courseId}?v={VersionOf(thumbnailPath)}";
    }

    public static string? ForAvatar(Guid userId, string? avatarPath)
    {
        return string.IsNullOrEmpty(avatarPath) ? null : $"/media/avatar/{userId}?v={VersionOf(avatarPath)}";
    }

    public static string ForLessonVideo(Guid lessonId)
    {
        return $"/media/video/{lessonId}";
    }

    private static string VersionOf(string relativePath)
    {
        var fileName = Path.GetFileNameWithoutExtension(relativePath);
        return fileName.Length > VersionLength ? fileName[..VersionLength] : fileName;
    }
}
