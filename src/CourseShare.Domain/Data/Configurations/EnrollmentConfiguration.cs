using CourseShare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseShare.Domain.Data.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("Enrollments");
        builder.ConfigureBaseEntity();

        builder.Property(enrollment => enrollment.UserId).HasMaxLength(450).IsRequired();
        builder.Property(enrollment => enrollment.LastAccessedAt).HasColumnType("datetime2");
        builder.Property(enrollment => enrollment.CompletedAt).HasColumnType("datetime2");

        builder.HasIndex(enrollment => new { enrollment.UserId, enrollment.CourseId }).IsUnique();
        builder.HasIndex(enrollment => enrollment.CourseId);
        builder.HasIndex(enrollment => enrollment.LastAccessedLessonId).HasFilter("[LastAccessedLessonId] IS NOT NULL");
    }
}
