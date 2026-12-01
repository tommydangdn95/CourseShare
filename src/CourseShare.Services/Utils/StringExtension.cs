namespace CourseShare.Services.Utils;

public static class StringExtension
{
    public static string? TrimToNull(this string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    public static string TrimOrEmpty(this string? text) =>
        text?.Trim() ?? string.Empty;
}
