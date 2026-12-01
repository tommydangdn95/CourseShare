using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using CourseShare.App.Infrastructure.Http;
using CourseShare.App.Infrastructure.Session;
using CourseShare.Services.Options;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.WebEncoders;

namespace CourseShare.App.Infrastructure.Startup;

public static class WebPresentationExtensions
{
    private const string AntiforgeryHeaderName = "RequestVerificationToken";
    private const string SessionCookieName = ".CourseShare.Session";
    private const string DataProtectionApplicationName = "CourseShare";

    private static readonly TimeSpan SessionIdleTimeout = TimeSpan.FromHours(2);

    public static IServiceCollection AddWebPresentation(this IServiceCollection services)
    {
        services.AddDataProtection().SetApplicationName(DataProtectionApplicationName);
        services.AddRouting(options => options.LowercaseUrls = true);

        services
            .AddControllersWithViews(options =>
            {
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
                VietnameseModelBindingMessages.Apply(options.ModelBindingMessageProvider);
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                options.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
                options.AllowInputFormatterExceptionMessages = false;
            });

        services.AddAntiforgery(options =>
        {
            options.HeaderName = AntiforgeryHeaderName;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });

        services.AddSession(options =>
        {
            options.Cookie.Name = SessionCookieName;
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.IdleTimeout = SessionIdleTimeout;
        });

        services.Configure<WebEncoderOptions>(options =>
            options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

        services.AddOptions<StorageOptions>().PostConfigure<IHostEnvironment>((options, environment) =>
            options.RootPath = StoragePaths.ToAbsolutePath(options.RootPath, environment));

        services.AddHttpContextAccessor();
        services.AddScoped<RecentlyViewedCourses>();
        return services;
    }
}
