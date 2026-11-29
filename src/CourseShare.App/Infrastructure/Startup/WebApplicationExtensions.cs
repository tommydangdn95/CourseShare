using CourseShare.App.Infrastructure.Http;
using CourseShare.App.Infrastructure.Storage;
using CourseShare.Domain.Data.Seed;

namespace CourseShare.App.Infrastructure.Startup;

public static class WebApplicationExtensions
{
    public static void EnsureStorageDirectories(this WebApplication application)
    {
        var rootPath = StoragePaths.ResolveRootPath(application.Configuration, application.Environment);
        StoragePaths.EnsureDirectoriesExist(rootPath);
    }

    public static async Task InitializeDatabaseAsync(this WebApplication application)
    {
        using var scope = application.Services.CreateScope();
        var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync();
    }

    public static void UseCourseSharePipeline(this WebApplication application)
    {
        if (!application.Environment.IsDevelopment())
        {
            application.UseExceptionHandler("/error/500");
            application.UseHsts();
        }

        application.UseStatusCodePagesWithReExecute("/error/{0}");
        application.UseMiddleware<SecurityHeadersMiddleware>();
        application.UseHttpsRedirection();
        application.UseStaticFiles();
        application.UseRouting();
        application.UseSession();
        application.UseAuthentication();
        application.UseAuthorization();
    }

    public static void MapCourseShareRoutes(this WebApplication application)
    {
        application.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
        application.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");
    }
}
