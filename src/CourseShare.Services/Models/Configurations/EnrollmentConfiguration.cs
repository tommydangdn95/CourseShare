using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseShare.Services.Models.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("Enrollments");
        builder.ConfigureBaseModel();

        builder.Property(enrollment => enrollment.LastAccessedDate).HasColumnType("datetime2");
        builder.Property(enrollment => enrollment.CompletedDate).HasColumnType("datetime2");

        builder.HasIndex(enrollment => new { enrollment.UserId, enrollment.CourseId }).IsUnique();
        builder.HasIndex(enrollment => enrollment.CourseId);
        builder.HasIndex(enrollment => enrollment.LastAccessedLessonId).HasFilter("[LastAccessedLessonId] IS NOT NULL");
    }
}
