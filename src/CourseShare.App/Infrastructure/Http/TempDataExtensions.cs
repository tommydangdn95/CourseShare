using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace CourseShare.App.Infrastructure.Http;

public static class TempDataExtensions
{
    private const string ToastKey = "Toast";

    public static void SetToast(this ITempDataDictionary tempData, string message) => tempData[ToastKey] = message;

    public static string? TakeToast(this ITempDataDictionary tempData) => tempData[ToastKey] as string;
}
