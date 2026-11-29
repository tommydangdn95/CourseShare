using CourseShare.Domain.Entities;
using CourseShare.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseShare.Domain.Data.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");
        builder.ConfigureBaseEntity();

        builder.Property(course => course.Title).HasMaxLength(200).IsRequired();
        builder.Property(course => course.Slug).HasMaxLength(220).IsRequired();
        builder.Property(course => course.ShortDescription).HasMaxLength(500).IsRequired();
        builder.Property(course => course.ThumbnailPath).HasMaxLength(500);
        builder.Property(course => course.Level).HasColumnType("tinyint");
        builder.Property(course => course.Status).HasColumnType("tinyint").HasDefaultValue(CourseStatus.Draft);
        builder.Property(course => course.InstructorId).HasMaxLength(450).IsRequired();
        builder.Property(course => course.LessonCount).HasDefaultValue(0);
        builder.Property(course => course.TotalDurationSeconds).HasDefaultValue(0);
        builder.Property(course => course.EnrollmentCount).HasDefaultValue(0);
        builder.Property(course => course.PublishedAt).HasColumnType("datetime2");

        builder.HasIndex(course => course.Slug).IsUnique();
        builder.HasIndex(course => course.CategoryId);
        builder.HasIndex(course => course.InstructorId);
        builder.HasIndex(course => new { course.Status, course.IsDeleted, course.PublishedAt })
            .IsDescending(false, false, true)
            .HasDatabaseName("IX_Courses_Status_IsDeleted_PublishedAt");
    }
}
