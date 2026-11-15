using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Infrastructure.Orleans.Storage;

namespace TeamProject.Infrastructure.FeatureFlags.Data
{
    internal class FeatureFlagEntityConfiguration : IEntityTypeConfiguration<FeatureFlagEntity>
    {
        public void Configure(EntityTypeBuilder<FeatureFlagEntity> builder)
        {
            builder
                .ToTable("platform_feature_flag")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();

            builder
                .Property(x => x.Description)
                .HasColumnName("description");

            builder
                .Property(x => x.IsEnabled)
                .HasColumnName("is_enabled");

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.UpdatedAt)
                .HasColumnName("updated_at");

            builder
                .Property(x => x.Version)
                .HasColumnName("row_version")
                .HasConversion<EntityVersionValueConverter>();
        }
    }
}
