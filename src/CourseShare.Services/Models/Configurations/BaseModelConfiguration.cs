using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseShare.Services.Models.Configurations;

internal static class BaseModelConfiguration
{
    public static void ConfigureBaseModel<TModel>(this EntityTypeBuilder<TModel> builder) where TModel : BaseModel
    {
        builder.HasKey(model => model.Id);
        builder.Property(model => model.Id).ValueGeneratedNever();
        builder.Property(model => model.CreatedDate).HasColumnType("datetime2").IsRequired();
        builder.Property(model => model.UpdatedDate).HasColumnType("datetime2");
        builder.Property(model => model.DeletedDate).HasColumnType("datetime2");
        builder.Property(model => model.IsDeleted).HasDefaultValue(false);
    }
}
