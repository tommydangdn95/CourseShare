using Microsoft.AspNetCore.Identity;

namespace CourseShare.Service.Identity;

public static class IdentityErrorFieldMapper
{
    public const string EmailFieldName = "Email";
    public const string CurrentPasswordFieldName = "CurrentPassword";

    private const string FormLevelField = "";
    private const string PasswordErrorCodePrefix = "Password";

    private static readonly HashSet<string> EmailErrorCodes = new(StringComparer.Ordinal)
    {
        nameof(IdentityErrorDescriber.DuplicateEmail),
        nameof(IdentityErrorDescriber.DuplicateUserName),
        nameof(IdentityErrorDescriber.InvalidEmail),
        nameof(IdentityErrorDescriber.InvalidUserName)
    };

    public static IReadOnlyDictionary<string, string[]> ToFieldErrors(IEnumerable<IdentityError> errors, string passwordFieldName) =>
        errors
            .GroupBy(error => FieldFor(error.Code, passwordFieldName))
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Description).Distinct().ToArray());

    private static string FieldFor(string errorCode, string passwordFieldName)
    {
        if (EmailErrorCodes.Contains(errorCode))
        {
            return EmailFieldName;
        }

        if (errorCode == nameof(IdentityErrorDescriber.PasswordMismatch))
        {
            return CurrentPasswordFieldName;
        }

        return errorCode.StartsWith(PasswordErrorCodePrefix, StringComparison.Ordinal) ? passwordFieldName : FormLevelField;
    }
}
