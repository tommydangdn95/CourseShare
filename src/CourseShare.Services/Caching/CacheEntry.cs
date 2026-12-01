namespace CourseShare.Services.Caching;

public sealed record CacheEntry(
    string Key,
    TimeSpan AbsoluteExpiration,
    TimeSpan? SlidingExpiration = null,
    bool BelongsToCourseListings = false)
{
    public static CacheEntry Categories() =>
        new(CacheKeys.CategoriesAll, CacheDurations.Categories);

    public static CacheEntry Home() =>
        new(CacheKeys.CoursesHome, CacheDurations.CoursesHome, BelongsToCourseListings: true);

    public static CacheEntry CourseList(string filterHash) =>
        new(CacheKeys.CoursesList(filterHash), CacheDurations.CoursesListAbsolute, CacheDurations.CoursesListSliding, true);

    public static CacheEntry CourseDetail(string slug) =>
        new(CacheKeys.CourseDetail(slug), CacheDurations.CourseDetail);

    public static CacheEntry CourseLessons(Guid courseId) =>
        new(CacheKeys.CourseLessons(courseId), CacheDurations.CourseLessons);
}
