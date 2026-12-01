using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CourseShare.Services.Utils;

public static partial class SlugGenerator
{
    public const int CategorySlugMaximumLength = 120;
    public const int CourseSlugMaximumLength = 220;

    private const string FallbackSlug = "item";
    private const int FirstDuplicateSuffix = 2;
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

        return slug.Length > maximumLength ? slug[..maximumLength].TrimEnd('-') : slug;
    }

    public static async Task<string> GenerateUniqueAsync(string text, int maximumLength, Func<string, Task<bool>> slugExistsAsync)
    {
        var baseSlug = Generate(text, maximumLength - ReservedSuffixLength);
        if (baseSlug.Length == 0)
        {
            baseSlug = FallbackSlug;
        }

        var candidateSlug = baseSlug;
        var suffix = FirstDuplicateSuffix;
        while (await slugExistsAsync(candidateSlug))
        {
            candidateSlug = $"{baseSlug}-{suffix}";
            suffix++;
        }

        return candidateSlug;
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
