using CourseShare.Service.Dtos.Accounts;
using Microsoft.AspNetCore.Identity;

namespace CourseShare.App.Infrastructure.Identity;

public static class IdentityErrorFieldMapper
{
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
            return nameof(RegisterAccountCommand.Email);
        }

        if (errorCode == nameof(IdentityErrorDescriber.PasswordMismatch))
        {
            return nameof(ChangePasswordCommand.CurrentPassword);
        }

        return errorCode.StartsWith(PasswordErrorCodePrefix, StringComparison.Ordinal) ? passwordFieldName : FormLevelField;
    }
}
