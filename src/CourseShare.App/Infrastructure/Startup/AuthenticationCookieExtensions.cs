using CourseShare.App.Infrastructure.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CourseShare.App.Infrastructure.Startup;

public static class AuthenticationCookieExtensions
{
    public const string LoginPath = "/account/login";
    public const string AccessDeniedPath = "/account/accessdenied";

    private const string AuthenticationCookieName = ".CourseShare.Auth";

    private static readonly TimeSpan CookieLifetime = TimeSpan.FromDays(7);

    public static IServiceCollection AddAuthenticationCookie(this IServiceCollection services)
    {
        return services.ConfigureApplicationCookie(ConfigureAuthenticationCookie);
    }

    private static void ConfigureAuthenticationCookie(CookieAuthenticationOptions options)
    {
        options.Cookie.Name = AuthenticationCookieName;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = LoginPath;
        options.AccessDeniedPath = AccessDeniedPath;
        options.ExpireTimeSpan = CookieLifetime;
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = RedirectToLoginOrRespondUnauthorized;
        options.Events.OnRedirectToAccessDenied = RedirectToAccessDeniedOrRespondForbidden;
    }

    private static Task RedirectToLoginOrRespondUnauthorized(RedirectContext<CookieAuthenticationOptions> context)
    {
        return RedirectOrRespondWithStatusCode(context, StatusCodes.Status401Unauthorized);
    }

    private static Task RedirectToAccessDeniedOrRespondForbidden(RedirectContext<CookieAuthenticationOptions> context)
    {
        return RedirectOrRespondWithStatusCode(context, StatusCodes.Status403Forbidden);
    }

    private static Task RedirectOrRespondWithStatusCode(RedirectContext<CookieAuthenticationOptions> context, int ajaxStatusCode)
    {
        if (context.Request.IsAjaxRequest())
        {
            context.Response.StatusCode = ajaxStatusCode;
        }
        else
        {
            context.Response.Redirect(context.RedirectUri);
        }

        return Task.CompletedTask;
    }
}
