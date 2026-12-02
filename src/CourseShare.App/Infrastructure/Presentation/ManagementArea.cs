namespace CourseShare.App.Infrastructure.Presentation;

public static class ManagementArea
{
    public const string Admin = "Admin";
    public const string Instructor = "Instructor";
    public const string AdminBasePath = "/admin";
    public const string InstructorBasePath = "/instructor";

    public static string BasePathFor(string? area)
    {
        return string.Equals(area, Admin, StringComparison.OrdinalIgnoreCase) ? AdminBasePath : InstructorBasePath;
    }
}
