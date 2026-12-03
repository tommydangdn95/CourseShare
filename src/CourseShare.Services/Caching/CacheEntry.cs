namespace CourseShare.Services.Caching;

public sealed record CacheEntry(string Key, TimeSpan AbsoluteExpiration)
{
    public static CacheEntry CourseDetail(Guid courseId)
    {
        return new(CacheKeys.CourseDetail(courseId), CacheDurations.CourseDetail);
    }

    public static CacheEntry CourseLessons(Guid courseId)
    {
        return new(CacheKeys.CourseLessons(courseId), CacheDurations.CourseLessons);
    }
}
