using CourseShare.Services.Consts;

namespace CourseShare.App.Infrastructure.Startup;

public static class StoragePaths
{
    private static readonly string[] RequiredSubdirectories = { 
        UploadConst.VideoDirectory, 
        UploadConst.ImageDirectory 
    };

    public static string ToAbsolutePath(string rootPath, IHostEnvironment environment)
    {
        return Path.GetFullPath(Path.Combine(environment.ContentRootPath, rootPath));
    }

    public static void EnsureDirectoriesExist(string rootPath)
    {
        foreach (var subdirectory in RequiredSubdirectories)
        {
            Directory.CreateDirectory(Path.Combine(rootPath, subdirectory));
        }
    }
}
