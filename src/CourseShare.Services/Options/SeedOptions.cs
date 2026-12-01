namespace CourseShare.Services.Options;

public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    public string DefaultPassword { get; set; } = string.Empty;
}
