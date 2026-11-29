using Microsoft.EntityFrameworkCore;

namespace CourseShare.Domain.Data.Seed;

public sealed class DatabaseInitializer
{
    private readonly AppDbContext _dbContext;
    private readonly IEnumerable<IDataSeeder> _seeders;

    public DatabaseInitializer(AppDbContext dbContext, IEnumerable<IDataSeeder> seeders)
    {
        _dbContext = dbContext;
        _seeders = seeders;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.MigrateAsync(cancellationToken);

        foreach (var seeder in _seeders.OrderBy(seeder => seeder.Order))
        {
            await seeder.SeedAsync(cancellationToken);
        }
    }
}
