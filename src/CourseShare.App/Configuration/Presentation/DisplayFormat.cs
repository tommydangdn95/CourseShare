using System.Globalization;
using CourseShare.Services.Enums;
using CourseShare.Services.Utils;

namespace CourseShare.App.Configuration.Presentation;

public static class DisplayFormat
{
    private const int SecondsPerMinute = 60;
    private const int SecondsPerHour = 3600;
    private const double BytesPerKilobyte = 1024;
    private const int FullProgressPercent = 100;

    private static readonly TimeSpan DisplayUtcOffset = TimeSpan.FromHours(7);
    private static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("vi-VN");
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

        return $"{size.ToString("0.#", DisplayCulture)} {FileSizeUnits[unitIndex]}";
    }

    public static string Date(DateTime utcDateTime)
    {
        return (utcDateTime + DisplayUtcOffset).ToString("dd/MM/yyyy", DisplayCulture);
    }

    public static string Number(int value)
    {
        return value.ToString("N0", DisplayCulture);
    }

    public static string Label<TEnum>(TEnum value) where TEnum : struct, Enum
    {
        return EnumHelper.GetDisplayName(value);
    }

    public static string StatusBadgeClass(CourseStatus status)
    {
        switch (status)
        {
            case CourseStatus.Published:
                return "cs-badge-published";
            case CourseStatus.Hidden:
                return "cs-badge-hidden";
            default:
                return "cs-badge-draft";
        }
    }

    public static string CourseMeta(int lessonCount, int totalDurationSeconds, CourseLevel level)
    {
        return $"{lessonCount} bài · {Duration(totalDurationSeconds)} · {Label(level)}";
    }

    public static string ProgressWidth(int percent)
    {
        return $"width: {Math.Clamp(percent, 0, FullProgressPercent)}%";
    }
}
