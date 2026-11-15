using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class SubgroupProtocolConfiguration : IEntityTypeConfiguration<SubgroupProtocolEntity>
    {
        public void Configure(EntityTypeBuilder<SubgroupProtocolEntity> builder)
        {
            builder
                .ToTable("subgroup_protocol")
                .HasKey(x => x.SubgroupId);

            builder
                .Property(x => x.SubgroupId)
                .HasColumnName("subgroup_id")
                .HasConversion<SubgroupIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.Filename)
                .HasColumnName("filename");

            builder
                .Property(x => x.FileId)
                .HasColumnName("file_id")
                .ValueGeneratedOnAdd();
        }
    }
}
