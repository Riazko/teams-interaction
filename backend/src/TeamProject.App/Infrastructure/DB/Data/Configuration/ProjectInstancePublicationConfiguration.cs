using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class ProjectInstancePublicationConfiguration : IEntityTypeConfiguration<ProjectInstancePublicationEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectInstancePublicationEntity> builder)
        {
            builder
                .ToTable("project_instance_publication")
                .HasKey(x => x.InstanceId);

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.PublishedAt)
                .HasColumnName("published_at");

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.Role)
                .HasColumnName("role");

            builder
                .Property(x => x.Comment)
                .HasColumnName("comment");
        }
    }
}
