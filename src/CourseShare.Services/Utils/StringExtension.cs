namespace CourseShare.Services.Utils;

public static class StringExtension
{
    public static string? TrimToNull(this string? text)
    {
        return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }
}
