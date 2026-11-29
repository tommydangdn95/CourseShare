using CourseShare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseShare.Domain.Data.Configurations;

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("Lessons");
        builder.ConfigureBaseEntity();

        builder.Property(lesson => lesson.Title).HasMaxLength(200).IsRequired();
        builder.Property(lesson => lesson.VideoPath).HasMaxLength(500).IsRequired();
        builder.Property(lesson => lesson.VideoContentType).HasMaxLength(50).IsUnicode(false).IsRequired();
        builder.Property(lesson => lesson.OriginalFileName).HasMaxLength(255).IsRequired();
        builder.Property(lesson => lesson.DurationSeconds).HasDefaultValue(0);
        builder.Property(lesson => lesson.IsPreview).HasDefaultValue(false);

        builder.HasIndex(lesson => new { lesson.CourseId, lesson.OrderIndex });
    }
}
