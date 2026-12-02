using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace CourseShare.App.Infrastructure.Http;

public static class VietnameseModelBindingMessages
{
    private const string InvalidValue = "Giá trị không hợp lệ.";
    private const string NumberRequired = "Vui lòng nhập một số.";
    private const string ValueRequired = "Vui lòng nhập giá trị.";
    private const string BodyRequired = "Thiếu dữ liệu gửi lên.";

    public static void Apply(DefaultModelBindingMessageProvider provider)
    {
        provider.SetAttemptedValueIsInvalidAccessor(InvalidValueForField);
        provider.SetNonPropertyAttemptedValueIsInvalidAccessor(InvalidValueFor);
        provider.SetUnknownValueIsInvalidAccessor(InvalidValueFor);
        provider.SetNonPropertyUnknownValueIsInvalidAccessor(InvalidValueMessage);
        provider.SetValueIsInvalidAccessor(InvalidValueFor);
        provider.SetValueMustBeANumberAccessor(NumberRequiredFor);
        provider.SetNonPropertyValueMustBeANumberAccessor(NumberRequiredMessage);
        provider.SetMissingBindRequiredValueAccessor(ValueRequiredFor);
        provider.SetMissingKeyOrValueAccessor(ValueRequiredMessage);
        provider.SetValueMustNotBeNullAccessor(ValueRequiredFor);
        provider.SetMissingRequestBodyRequiredValueAccessor(BodyRequiredMessage);
    }

    private static string InvalidValueForField(string attemptedValue, string fieldName)
    {
        return InvalidValue;
    }

    private static string InvalidValueFor(string value)
    {
        return InvalidValue;
    }

    private static string InvalidValueMessage()
    {
        return InvalidValue;
    }

    private static string NumberRequiredFor(string fieldName)
    {
        return NumberRequired;
    }

    private static string NumberRequiredMessage()
    {
        return NumberRequired;
    }

    private static string ValueRequiredFor(string fieldName)
    {
        return ValueRequired;
    }

    private static string ValueRequiredMessage()
    {
        return ValueRequired;
    }

    private static string BodyRequiredMessage()
    {
        return BodyRequired;
    }
}
