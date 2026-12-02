using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CourseShare.Services.Utils;

public static partial class SlugGenerator
{
    public const int CategorySlugMaximumLength = 120;
    public const int CourseSlugMaximumLength = 220;
    public const int FirstDuplicateSuffix = 2;

    private const string FallbackSlug = "item";
    private const int ReservedSuffixLength = 4;

    public static string Generate(string text, int maximumLength)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        var lowercaseText = text.Trim().ToLowerInvariant().Replace('đ', 'd');
        var textWithoutDiacritics = RemoveDiacritics(lowercaseText);
        var slug = NonAlphanumericCharacters().Replace(textWithoutDiacritics, "-").Trim('-');
        if (slug.Length <= maximumLength)
        {
            return slug;
        }

        return slug[..maximumLength].TrimEnd('-');
    }

    public static string CreateBaseSlug(string text, int maximumLength)
    {
        var baseSlug = Generate(text, maximumLength - ReservedSuffixLength);
        if (baseSlug.Length == 0)
        {
            return FallbackSlug;
        }

        return baseSlug;
    }

    public static string AppendSuffix(string baseSlug, int suffix)
    {
        return $"{baseSlug}-{suffix}";
    }

    private static string RemoveDiacritics(string text)
    {
        var decomposedText = text.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposedText.Length);

        foreach (var character in decomposedText)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumericCharacters();
}
