using CourseShare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseShare.Domain.Data.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(user => user.FullName).HasMaxLength(100).IsRequired();
        builder.Property(user => user.AvatarPath).HasMaxLength(500);
        builder.Property(user => user.Bio).HasMaxLength(1000);
        builder.Property(user => user.CreatedAt).HasColumnType("datetime2").IsRequired();
    }
}
