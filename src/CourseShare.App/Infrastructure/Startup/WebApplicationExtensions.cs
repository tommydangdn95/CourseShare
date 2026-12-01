using CourseShare.App.Infrastructure.Http;
using CourseShare.Services.Data;
using CourseShare.Services.Options;
using Microsoft.Extensions.Options;

namespace CourseShare.App.Infrastructure.Startup;

public static class WebApplicationExtensions
{
    public static async Task SeedDevelopmentDataAsync(this WebApplication app)
    {
        var storageOptions = app.Services.GetRequiredService<IOptions<StorageOptions>>().Value;
        StoragePaths.EnsureDirectoriesExist(storageOptions.RootPath);

        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        using var scope = app.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<SeedData>().SeedAsync();
    }

    public static void UseWebPipeline(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/error/500");
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/error/{0}");
        app.UseMiddleware<SecurityHeadersMiddleware>();
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseSession();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
    }
}
