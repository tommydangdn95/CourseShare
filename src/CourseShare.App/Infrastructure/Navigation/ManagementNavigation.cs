namespace CourseShare.App.Infrastructure.Navigation;

public static class ManagementNavigation
{
    private const string AdminArea = "Admin";

    private static readonly IReadOnlyList<ManagementNavigationItem> AdminItems = new[]
    {
        new ManagementNavigationItem("Dashboard", "/admin", "bi-grid", "Tổng quan"),
        new ManagementNavigationItem("Categories", "/admin/categories", "bi-tags", "Danh mục"),
        new ManagementNavigationItem("Courses", "/admin/courses", "bi-collection-play", "Khóa học"),
        new ManagementNavigationItem("Users", "/admin/users", "bi-people", "Người dùng")
    };

    private static readonly IReadOnlyList<ManagementNavigationItem> InstructorItems = new[]
    {
        new ManagementNavigationItem("Courses", "/instructor/courses", "bi-collection-play", "Khóa học của tôi")
    };

    public static ManagementNavigationMenu ForArea(string? area) =>
        IsAdminArea(area)
            ? new ManagementNavigationMenu("Quản trị", AdminItems)
            : new ManagementNavigationMenu("Giảng viên", InstructorItems);

    private static bool IsAdminArea(string? area) =>
        string.Equals(area, AdminArea, StringComparison.OrdinalIgnoreCase);
}

public sealed record ManagementNavigationMenu(string Title, IReadOnlyList<ManagementNavigationItem> Items);

public sealed record ManagementNavigationItem(string ControllerName, string Href, string IconClass, string Text)
{
    public bool IsActiveFor(string? currentControllerName) =>
        string.Equals(ControllerName, currentControllerName, StringComparison.OrdinalIgnoreCase);
}
