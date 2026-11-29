using CourseShare.Domain.Common;
using CourseShare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CourseShare.Domain.Data.Interceptors;

public sealed class AuditTimestampInterceptor : SaveChangesInterceptor
{
    private readonly TimeProvider _timeProvider;

    public AuditTimestampInterceptor(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplyTimestamps(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
        InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ApplyTimestamps(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyTimestamps(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        ApplyEntityTimestamps(context, now);
        ApplyUserCreationTimestamps(context, now);
    }

    private static void ApplyEntityTimestamps(DbContext context, DateTime now)
    {
        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                var createdAt = entry.Property(entity => entity.CreatedAt);
                createdAt.IsModified = createdAt.CurrentValue != createdAt.OriginalValue;
                entry.Entity.UpdatedAt = now;
            }
        }
    }

    private static void ApplyUserCreationTimestamps(DbContext context, DateTime now)
    {
        var newUsers = context.ChangeTracker.Entries<ApplicationUser>()
            .Where(entry => entry.State == EntityState.Added && entry.Entity.CreatedAt == default);

        foreach (var entry in newUsers)
        {
            entry.Entity.CreatedAt = now;
        }
    }
}
