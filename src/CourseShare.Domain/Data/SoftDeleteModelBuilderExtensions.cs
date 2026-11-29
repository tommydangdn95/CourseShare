using System.Linq.Expressions;
using CourseShare.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Domain.Data;

public static class SoftDeleteModelBuilderExtensions
{
    public static void ApplySoftDeleteQueryFilters(this ModelBuilder builder)
    {
        var softDeletableTypes = builder.Model.GetEntityTypes()
            .Select(entityType => entityType.ClrType)
            .Where(clrType => typeof(BaseEntity).IsAssignableFrom(clrType));

        foreach (var clrType in softDeletableTypes)
        {
            builder.Entity(clrType).HasQueryFilter(BuildNotDeletedFilter(clrType));
        }
    }

    private static LambdaExpression BuildNotDeletedFilter(Type clrType)
    {
        var entity = Expression.Parameter(clrType, "entity");
        var isDeleted = Expression.Property(entity, nameof(BaseEntity.IsDeleted));
        return Expression.Lambda(Expression.Not(isDeleted), entity);
    }
}
