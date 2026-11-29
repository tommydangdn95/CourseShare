using CourseShare.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseShare.Domain.Data.Configurations;

internal static class BaseEntityConfiguration
{
    public static void ConfigureBaseEntity<TEntity>(this EntityTypeBuilder<TEntity> builder) where TEntity : BaseEntity
    {
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.CreatedAt).HasColumnType("datetime2").IsRequired();
        builder.Property(entity => entity.UpdatedAt).HasColumnType("datetime2").IsRequired();
        builder.Property(entity => entity.IsDeleted).HasDefaultValue(false);
        builder.Property(entity => entity.DeletedAt).HasColumnType("datetime2");
    }
}
