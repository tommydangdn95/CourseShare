using CourseShare.Service.Access;
using CourseShare.Service.Caching;
using CourseShare.Service.Implementations;
using CourseShare.Service.Interfaces;
using CourseShare.Service.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CourseShare.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddServiceLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));
        services.TryAddSingleton(TimeProvider.System);

        services.AddSingleton<ICatalogCache, CatalogCache>();
        services.AddScoped<CourseAccessPolicy>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();

        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICourseManagementService, CourseManagementService>();
        services.AddScoped<ILessonManagementService, LessonManagementService>();
        services.AddScoped<ICourseCatalogService, CourseCatalogService>();
        services.AddScoped<IEnrollmentService, EnrollmentService>();
        services.AddScoped<ILearningService, LearningService>();
        services.AddScoped<IMediaService, MediaService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
