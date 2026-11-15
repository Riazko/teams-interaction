using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class ProjectInstancePermissionToPublishConfiguration : IEntityTypeConfiguration<ProjectInstancePermissionToPublish>
    {
        public void Configure(EntityTypeBuilder<ProjectInstancePermissionToPublish> builder)
        {
            builder
                .ToTable("project_instance_permission_to_publish")
                .HasKey(x => x.InstanceId);

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.Publish)
                .HasColumnName("publish");

            builder
                .Property(x => x.Comment)
                .HasColumnName("comment");

            builder
                .Property(x => x.UpdatedAt)
                .HasColumnName("updated_at");
        }
    }
}
