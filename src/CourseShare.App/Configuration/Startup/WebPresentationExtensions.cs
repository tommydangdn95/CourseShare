using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using CourseShare.App.Configuration.Http;
using CourseShare.App.Configuration.Session;
using CourseShare.Services.Options;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.WebEncoders;

namespace CourseShare.App.Configuration.Startup;

public static class WebPresentationExtensions
{
    private const string AntiforgeryHeaderName = "RequestVerificationToken";
    private const string SessionCookieName = ".CourseShare.Session";
    private const string DataProtectionApplicationName = "CourseShare";

    private static readonly TimeSpan SessionIdleTimeout = TimeSpan.FromHours(2);

    public static IServiceCollection AddWebPresentation(this IServiceCollection services)
    {
        services.AddDataProtection().SetApplicationName(DataProtectionApplicationName);
        services.AddRouting(ConfigureRouting);
        services.AddControllersWithViews(ConfigureMvc).AddViewOptions(ConfigureView).AddJsonOptions(ConfigureJson);
        services.AddAntiforgery(ConfigureAntiforgery);
        services.AddSession(ConfigureSession);
        services.Configure<WebEncoderOptions>(ConfigureWebEncoder);
        services.AddOptions<StorageOptions>().PostConfigure<IHostEnvironment>(ConfigureStoragePath);
        services.AddHttpContextAccessor();
        services.AddScoped<RecentlyViewedCourses>();
        return services;
    }

    private static void ConfigureRouting(RouteOptions options)
    {
        options.LowercaseUrls = true;
    }

    private static void ConfigureMvc(MvcOptions options)
    {
        var antiforgeryFilter = new AutoValidateAntiforgeryTokenAttribute();
        options.Filters.Add(antiforgeryFilter);
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        LanguageModelBindingMessages.Apply(options.ModelBindingMessageProvider);
    }

    private static void ConfigureView(MvcViewOptions options)
    {
        options.HtmlHelperOptions.ClientValidationEnabled = false;
    }

    private static void ConfigureJson(JsonOptions options)
    {
        var encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Encoder = encoder;
        options.AllowInputFormatterExceptionMessages = false;
    }

    private static void ConfigureAntiforgery(AntiforgeryOptions options)
    {
        options.HeaderName = AntiforgeryHeaderName;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    }

    private static void ConfigureSession(SessionOptions options)
    {
        options.Cookie.Name = SessionCookieName;
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.IdleTimeout = SessionIdleTimeout;
    }

    private static void ConfigureWebEncoder(WebEncoderOptions options)
    {
        var encoderSettings = new TextEncoderSettings(UnicodeRanges.All);
        options.TextEncoderSettings = encoderSettings;
    }

    private static void ConfigureStoragePath(StorageOptions options, IHostEnvironment environment)
    {
        options.RootPath = StoragePaths.ToAbsolutePath(options.RootPath, environment);
    }
}
