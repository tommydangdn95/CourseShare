namespace CourseShare.App.Infrastructure.Http;

public static class HttpRequestExtensions
{
    public const string ApiPathPrefix = "/api";

    private const string AjaxRequestHeaderValue = "XMLHttpRequest";

    public static bool IsApiRequest(this HttpRequest request) =>
        IsApiPath(request.Path) || IsAjaxRequest(request);

    public static bool IsApiPath(PathString path) =>
        path.StartsWithSegments(ApiPathPrefix, StringComparison.OrdinalIgnoreCase);

    private static bool IsAjaxRequest(HttpRequest request) =>
        string.Equals(request.Headers.XRequestedWith, AjaxRequestHeaderValue, StringComparison.OrdinalIgnoreCase);
}
