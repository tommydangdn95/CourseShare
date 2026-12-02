using System.Linq.Expressions;
using CourseShare.Services.Models._Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Services.Models;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories
    {
        get
        {
            return Set<Category>();
        }
    }

    public DbSet<Course> Courses
    {
        get
        {
            return Set<Course>();
        }
    }

    public DbSet<Lesson> Lessons
    {
        get
        {
            return Set<Lesson>();
        }
    }

    public DbSet<Enrollment> Enrollments
    {
        get
        {
            return Set<Enrollment>();
        }
    }

    public DbSet<LessonProgress> LessonProgresses
    {
        get
        {
            return Set<LessonProgress>();
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        ApplySoftDeleteQueryFilters(builder);
    }

    private static void ApplySoftDeleteQueryFilters(ModelBuilder builder)
    {
        var softDeletableTypes = builder.Model.GetEntityTypes()
            .Select(entityType => entityType.ClrType)
            .Where(clrType => typeof(BaseModel).IsAssignableFrom(clrType));

        foreach (var clrType in softDeletableTypes)
        {
            builder.Entity(clrType).HasQueryFilter(BuildNotDeletedFilter(clrType));
        }
    }

    private static LambdaExpression BuildNotDeletedFilter(Type clrType)
    {
        var entity = Expression.Parameter(clrType, "entity");
        var isDeleted = Expression.Property(entity, nameof(BaseModel.IsDeleted));
        return Expression.Lambda(Expression.Not(isDeleted), entity);
    }
}
