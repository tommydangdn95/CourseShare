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
        provider.SetAttemptedValueIsInvalidAccessor((attemptedValue, fieldName) => InvalidValue);
        provider.SetNonPropertyAttemptedValueIsInvalidAccessor(attemptedValue => InvalidValue);
        provider.SetUnknownValueIsInvalidAccessor(fieldName => InvalidValue);
        provider.SetNonPropertyUnknownValueIsInvalidAccessor(() => InvalidValue);
        provider.SetValueIsInvalidAccessor(attemptedValue => InvalidValue);
        provider.SetValueMustBeANumberAccessor(fieldName => NumberRequired);
        provider.SetNonPropertyValueMustBeANumberAccessor(() => NumberRequired);
        provider.SetMissingBindRequiredValueAccessor(fieldName => ValueRequired);
        provider.SetMissingKeyOrValueAccessor(() => ValueRequired);
        provider.SetValueMustNotBeNullAccessor(fieldName => ValueRequired);
        provider.SetMissingRequestBodyRequiredValueAccessor(() => BodyRequired);
    }
}
