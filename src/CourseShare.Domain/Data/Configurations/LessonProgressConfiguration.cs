using CourseShare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseShare.Domain.Data.Configurations;

public class LessonProgressConfiguration : IEntityTypeConfiguration<LessonProgress>
{
    public void Configure(EntityTypeBuilder<LessonProgress> builder)
    {
        builder.ToTable("LessonProgresses");
        builder.ConfigureBaseEntity();

        builder.Property(progress => progress.UserId).HasMaxLength(450).IsRequired();
        builder.Property(progress => progress.CompletedAt).HasColumnType("datetime2").IsRequired();

        builder.HasIndex(progress => new { progress.UserId, progress.LessonId }).IsUnique();
        builder.HasIndex(progress => new { progress.UserId, progress.CourseId });
        builder.HasIndex(progress => progress.LessonId);
    }
}
