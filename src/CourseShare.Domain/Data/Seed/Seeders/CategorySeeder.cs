using CourseShare.Domain.Common;
using CourseShare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Domain.Data.Seed.Seeders;

public sealed class CategorySeeder : IDataSeeder
{
    private const int SlugMaximumLength = 120;

    private readonly AppDbContext _dbContext;

    public CategorySeeder(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public int Order => 3;

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await _dbContext.Categories.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            return;
        }

        var categories = SampleCatalog.Categories.Select((sampleCategory, index) => new Category
        {
            Name = sampleCategory.Name,
            Slug = SlugGenerator.Generate(sampleCategory.Name, SlugMaximumLength),
            Description = sampleCategory.Description,
            DisplayOrder = index + 1
        });

        _dbContext.Categories.AddRange(categories);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
