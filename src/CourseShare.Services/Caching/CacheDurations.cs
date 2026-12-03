namespace CourseShare.Services.Caching;

public static class CacheDurations
{
    public static readonly TimeSpan CourseDetail = TimeSpan.FromMinutes(10);
    public static readonly TimeSpan CourseLessons = TimeSpan.FromMinutes(10);
}
