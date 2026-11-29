namespace CourseShare.Domain.Data.Seed;

public interface IDataSeeder
{
    int Order { get; }

    Task SeedAsync(CancellationToken cancellationToken);
}
