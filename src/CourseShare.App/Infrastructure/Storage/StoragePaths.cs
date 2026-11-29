using CourseShare.Service.Options;

namespace CourseShare.App.Infrastructure.Storage;

public static class StoragePaths
{
    private static readonly string[] RequiredSubdirectories = { "videos", "images" };

    public static string ResolveRootPath(IConfiguration configuration, IHostEnvironment environment)
    {
        var storageOptions = configuration.GetSection(StorageOptions.SectionName).Get<StorageOptions>() ?? new StorageOptions();
        return ToAbsolutePath(storageOptions.RootPath, environment);
    }

    public static string ToAbsolutePath(string rootPath, IHostEnvironment environment) =>
        Path.GetFullPath(Path.Combine(environment.ContentRootPath, rootPath));

    public static void EnsureDirectoriesExist(string rootPath)
    {
        foreach (var subdirectory in RequiredSubdirectories)
        {
            Directory.CreateDirectory(Path.Combine(rootPath, subdirectory));
        }
    }
}
