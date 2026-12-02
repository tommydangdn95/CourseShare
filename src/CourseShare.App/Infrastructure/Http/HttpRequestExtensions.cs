namespace CourseShare.App.Infrastructure.Http;

public static class HttpRequestExtensions
{
    private const string AjaxRequestHeaderValue = "XMLHttpRequest";

    public static bool IsAjaxRequest(this HttpRequest request)
    {
        return string.Equals(request.Headers.XRequestedWith, AjaxRequestHeaderValue, StringComparison.OrdinalIgnoreCase);
    }
}
