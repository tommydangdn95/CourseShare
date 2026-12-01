using System.Globalization;
using CourseShare.Domain.Common;
using CourseShare.Domain.Enums;
using CourseShare.Service.Dtos.Courses;

namespace CourseShare.App.Infrastructure.Presentation;

public static class DisplayFormat
{
    private const int SecondsPerMinute = 60;
    private const int SecondsPerHour = 3600;
    private const double BytesPerKilobyte = 1024;
    private const int FullProgressPercent = 100;

    private static readonly TimeSpan VietnamUtcOffset = TimeSpan.FromHours(7);
    private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");
    private static readonly string[] FileSizeUnits = { "B", "KB", "MB", "GB" };

    public static string Duration(int totalSeconds)
    {
        var seconds = Math.Max(0, totalSeconds);
        var hours = seconds / SecondsPerHour;
        var minutes = seconds % SecondsPerHour / SecondsPerMinute;

        if (hours > 0)
        {
            return minutes > 0 ? $"{hours} giờ {minutes} phút" : $"{hours} giờ";
        }

        return minutes > 0 ? $"{minutes} phút" : $"{seconds} giây";
    }

    public static string Clock(int totalSeconds)
    {
        var duration = TimeSpan.FromSeconds(Math.Max(0, totalSeconds));
        return duration.TotalHours >= 1
            ? $"{(int)duration.TotalHours}:{duration.Minutes:00}:{duration.Seconds:00}"
            : $"{duration.Minutes}:{duration.Seconds:00}";
    }

    public static string FileSize(long bytes)
    {
        double size = Math.Max(0, bytes);
        var unitIndex = 0;
        while (size >= BytesPerKilobyte && unitIndex < FileSizeUnits.Length - 1)
        {
            size /= BytesPerKilobyte;
            unitIndex++;
        }

        return $"{size.ToString("0.#", VietnameseCulture)} {FileSizeUnits[unitIndex]}";
    }

    public static string Date(DateTime utcDateTime) =>
        (utcDateTime + VietnamUtcOffset).ToString("dd/MM/yyyy", VietnameseCulture);

    public static string Number(int value) => value.ToString("N0", VietnameseCulture);

    public static string LevelLabel(CourseLevel level) => level switch
    {
        CourseLevel.Intermediate => "Trung cấp",
        CourseLevel.Advanced => "Nâng cao",
        _ => "Cơ bản"
    };

    public static string StatusLabel(CourseStatus status) => status switch
    {
        CourseStatus.Published => "Đang xuất bản",
        CourseStatus.Hidden => "Đã ẩn",
        _ => "Nháp"
    };

    public static string StatusBadgeClass(CourseStatus status) => status switch
    {
        CourseStatus.Published => "cs-badge-published",
        CourseStatus.Hidden => "cs-badge-hidden",
        _ => "cs-badge-draft"
    };

    public static string RoleLabel(string role) => role switch
    {
        Roles.Admin => "Admin",
        Roles.Instructor => "Giảng viên",
        Roles.Student => "Học viên",
        _ => role
    };

    public static string CourseMeta(CourseCard course) =>
        $"{course.LessonCount} bài · {Duration(course.TotalDurationSeconds)} · {LevelLabel(course.Level)}";

    public static string ProgressWidth(int percent) =>
        $"width: {Math.Clamp(percent, 0, FullProgressPercent)}%";

    public static string Initials(string fullName)
    {
        var nameParts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (nameParts.Length == 0)
        {
            return "?";
        }

        var firstInitial = char.ToUpperInvariant(nameParts[0][0]);
        return nameParts.Length == 1 ? firstInitial.ToString() : $"{firstInitial}{char.ToUpperInvariant(nameParts[^1][0])}";
    }
}
