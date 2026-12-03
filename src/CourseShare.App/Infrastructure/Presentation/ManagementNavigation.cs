namespace CourseShare.App.Infrastructure.Presentation;

public static class ManagementNavigation
{
    private const string AdminArea = "Admin";

    private static readonly IReadOnlyList<ManagementNavigationItem> AdminItems = new[]
    {
        new ManagementNavigationItem("Dashboard", "/admin", "bi-grid", "Tổng quan"),
        new ManagementNavigationItem("Category", "/admin/category", "bi-tags", "Danh mục"),
        new ManagementNavigationItem("Course", "/admin/course", "bi-collection-play", "Khóa học"),
        new ManagementNavigationItem("User", "/admin/user", "bi-people", "Người dùng")
    };

    private static readonly IReadOnlyList<ManagementNavigationItem> InstructorItems = new[]
    {
        new ManagementNavigationItem("Dashboard", "/instructor", "bi-grid", "Tổng quan"),
        new ManagementNavigationItem("Course", "/instructor/course", "bi-collection-play", "Khóa học của tôi")
    };

    public static ManagementNavigationMenu ForArea(string? area)
    {
        return string.Equals(area, AdminArea, StringComparison.OrdinalIgnoreCase)
            ? new ManagementNavigationMenu("Quản trị", AdminItems)
            : new ManagementNavigationMenu("Giảng viên", InstructorItems);
    }
}

public sealed record ManagementNavigationMenu(string Title, IReadOnlyList<ManagementNavigationItem> Items);

public sealed record ManagementNavigationItem(string ControllerName, string Href, string IconClass, string Text)
{
    public bool IsActiveFor(string? currentControllerName)
    {
        return string.Equals(ControllerName, currentControllerName, StringComparison.OrdinalIgnoreCase) ||
            (ControllerName == "Course" && string.Equals(currentControllerName, "Lesson", StringComparison.OrdinalIgnoreCase));
    }
}
