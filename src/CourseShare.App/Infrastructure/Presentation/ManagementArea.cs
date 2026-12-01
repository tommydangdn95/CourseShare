using CourseShare.Service.Interfaces;

namespace CourseShare.App.Infrastructure.Presentation;

public static class ManagementArea
{
    public const string AdminBasePath = "/admin";
    public const string InstructorBasePath = "/instructor";

    private const string AdminAreaName = "admin";

    public static string BasePathFor(string? requestedArea, ICurrentUser currentUser) =>
        currentUser.IsAdmin && string.Equals(requestedArea, AdminAreaName, StringComparison.OrdinalIgnoreCase)
            ? AdminBasePath
            : InstructorBasePath;

    public static string BasePathForCurrentUser(ICurrentUser currentUser) =>
        currentUser.IsAdmin ? AdminBasePath : InstructorBasePath;
}
