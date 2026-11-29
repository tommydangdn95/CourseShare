namespace CourseShare.Service.Common;

public static class MediaUrls
{
    public const string MediaPrefix = "/media/";

    public static string? ForImage(string? relativePath) =>
        string.IsNullOrEmpty(relativePath) ? null : MediaPrefix + relativePath;

    public static string ForLessonVideo(int lessonId) => $"{MediaPrefix}lessons/{lessonId}/video";
}
