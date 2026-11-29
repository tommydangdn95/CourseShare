namespace CourseShare.App.ViewModels.Management;

public sealed record ManagementPage(
    string Title,
    string AreaBasePath,
    bool IsAdminArea,
    int? CourseId = null,
    int? LessonId = null);
