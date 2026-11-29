using Microsoft.AspNetCore.Mvc;

namespace CourseShare.App.Infrastructure.Http;

public static class UrlHelperExtensions
{
    private const string HomeUrl = "/";

    public static string LocalUrlOrHome(this IUrlHelper urlHelper, string? requestedUrl) =>
        !string.IsNullOrEmpty(requestedUrl) && urlHelper.IsLocalUrl(requestedUrl) ? requestedUrl : HomeUrl;
}
