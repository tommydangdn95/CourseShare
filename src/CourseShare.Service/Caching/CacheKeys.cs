namespace CourseShare.Service.Caching;

public static class CacheKeys
{
    public const string CategoriesAll = "categories:all";
    public const string CoursesHome = "courses:home";
    public const string CoursesListPrefix = "courses:list:";

    public static string CoursesList(string filterHash) => CoursesListPrefix + filterHash;
    public static string CourseDetail(string slug) => $"course:detail:{slug}";
    public static string CourseLessons(int courseId) => $"course:lessons:{courseId}";
}
