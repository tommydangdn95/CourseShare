namespace CourseShare.Domain.Data.Seed;

public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    public string DefaultPassword { get; set; } = string.Empty;
    public string StorageRootPath { get; set; } = string.Empty;
}
