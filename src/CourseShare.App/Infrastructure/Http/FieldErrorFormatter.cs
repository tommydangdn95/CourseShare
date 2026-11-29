using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CourseShare.App.Infrastructure.Http;

public static class FieldErrorFormatter
{
    public const string FormLevelKey = "";

    private const string JsonPathPrefix = "$.";
    private const string DefaultFieldMessage = "Giá trị không hợp lệ.";

    public static IReadOnlyDictionary<string, string[]>? Format(IReadOnlyDictionary<string, string[]> fieldErrors)
    {
        if (fieldErrors.Count == 0)
        {
            return null;
        }

        return fieldErrors.ToDictionary(
            fieldError => ToInputName(fieldError.Key),
            fieldError => KeepRelevantMessages(fieldError.Key, fieldError.Value));
    }

    public static IReadOnlyDictionary<string, string[]> Format(ModelStateDictionary modelState) =>
        modelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .ToDictionary(
                entry => ToInputName(entry.Key),
                entry => KeepRelevantMessages(entry.Key, entry.Value!.Errors.Select(ReadableMessage)));

    private static string[] KeepRelevantMessages(string fieldKey, IEnumerable<string> messages)
    {
        var distinctMessages = messages.Distinct();
        return fieldKey.Length == 0 ? distinctMessages.ToArray() : distinctMessages.Take(1).ToArray();
    }

    private static string ReadableMessage(ModelError error) =>
        string.IsNullOrEmpty(error.ErrorMessage) ? DefaultFieldMessage : error.ErrorMessage;

    private static string ToInputName(string key)
    {
        var fieldPath = key.StartsWith(JsonPathPrefix, StringComparison.Ordinal) ? key[JsonPathPrefix.Length..] : key;
        if (fieldPath.Length == 0 || char.IsLower(fieldPath[0]))
        {
            return fieldPath;
        }

        return char.ToLowerInvariant(fieldPath[0]) + fieldPath[1..];
    }
}
