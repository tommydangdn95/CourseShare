using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using CourseShare.App.Infrastructure.Http;
using CourseShare.App.Infrastructure.Identity;
using CourseShare.App.Infrastructure.Session;
using CourseShare.App.Infrastructure.Storage;
using CourseShare.Domain.Data;
using CourseShare.Domain.Data.Seed;
using CourseShare.Domain.Entities;
using CourseShare.Service;
using CourseShare.Service.Interfaces;
using CourseShare.Service.Options;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;

namespace CourseShare.App.Infrastructure.Startup;

public static class ServiceCollectionExtensions
{
    private const string ConnectionStringName = "DefaultConnection";
    private const string AntiforgeryHeaderName = "RequestVerificationToken";
    private const string AuthenticationCookieName = ".CourseShare.Auth";
    private const string SessionCookieName = ".CourseShare.Session";
    private const string DataProtectionApplicationName = "CourseShare";

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration) =>
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString(ConnectionStringName)));

    public static IServiceCollection AddIdentityWithCookies(this IServiceCollection services)
    {
        services.AddDataProtection().SetApplicationName(DataProtectionApplicationName);

        services
            .AddIdentity<ApplicationUser, IdentityRole>(ConfigureIdentity)
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders()
            .AddErrorDescriber<VietnameseIdentityErrorDescriber>()
            .AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>();

        services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(1));
        services.ConfigureApplicationCookie(ConfigureAuthenticationCookie);

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IAccountService, AccountService>();
        return services;
    }

    public static IServiceCollection AddWebPresentation(this IServiceCollection services)
    {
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
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = InvalidModelStateResponse.Create;
                options.SuppressMapClientErrors = true;
            });

        services.AddAntiforgery(options =>
        {
            options.HeaderName = AntiforgeryHeaderName;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });

        services.Configure<WebEncoderOptions>(options =>
            options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

        return services;
    }

    public static IServiceCollection AddSessionState(this IServiceCollection services) =>
        services.AddSession(options =>
        {
            options.Cookie.Name = SessionCookieName;
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.IdleTimeout = TimeSpan.FromHours(2);
        });

    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddMemoryCache();
        services.AddServiceLayer(configuration);
        services.PostConfigure<StorageOptions>(options =>
            options.RootPath = StoragePaths.ToAbsolutePath(options.RootPath, environment));
        services.AddScoped<RecentlyViewedCourses>();
        services.AddDatabaseSeeding(options =>
        {
            options.DefaultPassword = configuration[$"{SeedOptions.SectionName}:{nameof(SeedOptions.DefaultPassword)}"] ?? string.Empty;
            options.StorageRootPath = StoragePaths.ResolveRootPath(configuration, environment);
        });
        return services;
    }

    private static void ConfigureIdentity(IdentityOptions options)
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.AllowedForNewUsers = true;
    }

    private static void ConfigureAuthenticationCookie(CookieAuthenticationOptions options)
    {
        options.Cookie.Name = AuthenticationCookieName;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = "/account/login";
        options.AccessDeniedPath = "/account/access-denied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = context =>
            RedirectOrRespondWithStatusCode(context, StatusCodes.Status401Unauthorized);
        options.Events.OnRedirectToAccessDenied = context =>
            RedirectOrRespondWithStatusCode(context, StatusCodes.Status403Forbidden);
    }

    private static Task RedirectOrRespondWithStatusCode(
        RedirectContext<CookieAuthenticationOptions> context, int apiStatusCode)
    {
        if (context.Request.IsApiRequest())
        {
            context.Response.StatusCode = apiStatusCode;
        }
        else
        {
            context.Response.Redirect(context.RedirectUri);
        }

        return Task.CompletedTask;
    }
}
