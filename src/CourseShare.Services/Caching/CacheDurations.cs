namespace CourseShare.Services.Caching;

public static class CacheDurations
{
    public const int CoursesListHighestCachedPage = 3;

    public static readonly TimeSpan Categories = TimeSpan.FromMinutes(30);
    public static readonly TimeSpan CoursesHome = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan CoursesListAbsolute = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan CoursesListSliding = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan CourseDetail = TimeSpan.FromMinutes(10);
    public static readonly TimeSpan CourseLessons = TimeSpan.FromMinutes(10);
}
