using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseShare.Services.Models.Configurations;

public class LessonProgressConfiguration : IEntityTypeConfiguration<LessonProgress>
{
    public void Configure(EntityTypeBuilder<LessonProgress> builder)
    {
        builder.ToTable("LessonProgresses");
        builder.ConfigureBaseModel();

        builder.Property(progress => progress.CompletedDate).HasColumnType("datetime2").IsRequired();

        builder.HasIndex(progress => new { progress.UserId, progress.LessonId }).IsUnique();
        builder.HasIndex(progress => new { progress.UserId, progress.CourseId });
        builder.HasIndex(progress => progress.LessonId);
    }
}
