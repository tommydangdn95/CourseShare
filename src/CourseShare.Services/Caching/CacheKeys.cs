namespace CourseShare.Services.Caching;

public static class CacheKeys
{
    public static string CourseDetail(Guid courseId)
    {
        return $"{CourseRegion(courseId)}detail";
    }

    public static string CourseLessons(Guid courseId)
    {
        return $"{CourseRegion(courseId)}lessons";
    }

    private static string CourseRegion(Guid courseId)
    {
        return $"course:{courseId}:";
    }
}
