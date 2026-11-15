using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class ProjectInstanceProtocolConfiguration : IEntityTypeConfiguration<ProjectInstanceProtocolEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectInstanceProtocolEntity> builder)
        {
            builder
                .ToTable("project_instance_protocol")
                .HasKey(x => x.InstanceId);

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>()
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
                .HasColumnName("file_id");
        }
    }
}
