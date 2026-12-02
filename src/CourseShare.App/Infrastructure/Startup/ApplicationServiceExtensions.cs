using CourseShare.Services.Applications;
using CourseShare.Services.Caching;
using CourseShare.Services.Data;
using CourseShare.Services.Identity;
using CourseShare.Services.Models;
using CourseShare.Services.Models._Users;
using CourseShare.Services.Options;
using CourseShare.Services.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.App.Infrastructure.Startup;

public static class ApplicationServiceExtensions
{
    private const string ConnectionStringName = "DefaultConnection";
    private const int PasswordMinimumLength = 8;
    private const int MaximumFailedAccessAttempts = 5;

    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan SecurityStampValidationInterval = TimeSpan.FromMinutes(1);

    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(ConfigureDbContext);
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(ConfigureIdentity)
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders()
            .AddErrorDescriber<VietnameseIdentityErrorDescriber>()
            .AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>();
        services.Configure<SecurityStampValidatorOptions>(ConfigureSecurityStampValidator);

        services.AddMemoryCache();
        services.AddSingleton<ICatalogCache, CatalogCache>();

        var storageSection = configuration.GetSection(StorageOptions.SectionName);
        var seedSection = configuration.GetSection(SeedOptions.SectionName);
        services.Configure<StorageOptions>(storageSection);
        services.Configure<SeedOptions>(seedSection);

        AddRepositories(services);
        AddApplications(services);

        services.AddTransient<SeedData>();
        return services;
    }

    private static void ConfigureDbContext(IServiceProvider serviceProvider, DbContextOptionsBuilder options)
    {
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        options.UseSqlServer(connectionString);
    }

    private static void ConfigureIdentity(IdentityOptions options)
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = PasswordMinimumLength;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Lockout.MaxFailedAccessAttempts = MaximumFailedAccessAttempts;
        options.Lockout.DefaultLockoutTimeSpan = LockoutDuration;
        options.Lockout.AllowedForNewUsers = true;
    }

    private static void ConfigureSecurityStampValidator(SecurityStampValidatorOptions options)
    {
        options.ValidationInterval = SecurityStampValidationInterval;
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<ILessonRepository, LessonRepository>();
        services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        services.AddScoped<ILessonProgressRepository, LessonProgressRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IFileStorageRepository, FileStorageRepository>();
    }

    private static void AddApplications(IServiceCollection services)
    {
        services.AddScoped<IUploadService, UploadService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<ILessonService, LessonService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IEnrollmentService, EnrollmentService>();
        services.AddScoped<ILearningService, LearningService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IMediaService, MediaService>();
    }
}
