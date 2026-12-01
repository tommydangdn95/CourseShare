using CourseShare.Domain.Data.Seed.Seeders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CourseShare.Domain.Data.Seed;

public static class SeedingServiceCollectionExtensions
{
    public static IServiceCollection AddDatabaseSeeding(this IServiceCollection services, Action<SeedOptions> configureOptions)
    {
        services.Configure(configureOptions);
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<SampleVideoFile>();
        services.AddScoped<SampleThumbnails>();
        services.AddScoped<DatabaseInitializer>();
        services.AddScoped<IDataSeeder, RoleSeeder>();
        services.AddScoped<IDataSeeder, UserSeeder>();
        services.AddScoped<IDataSeeder, CategorySeeder>();
        services.AddScoped<IDataSeeder, CourseSeeder>();
        services.AddScoped<IDataSeeder, EnrollmentSeeder>();
        return services;
    }
}
