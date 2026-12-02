namespace CourseShare.Services.Caching;

public static class CacheKeys
{
    public const string CategoriesAll = "categories:all";
    public const string CoursesHome = "courses:home";
    public const string CoursesListPrefix = "courses:list:";

    public static string CoursesList(string filterHash)
    {
        return CoursesListPrefix + filterHash;
    }

    public static string CourseDetail(string slug)
    {
        return $"course:detail:{slug}";
    }

    public static string CourseLessons(Guid courseId)
    {
        return $"course:lessons:{courseId}";
    }
}
