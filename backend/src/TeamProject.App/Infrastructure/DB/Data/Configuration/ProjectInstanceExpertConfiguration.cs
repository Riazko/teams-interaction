using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class ProjectInstanceExpertConfiguration : IEntityTypeConfiguration<ProjectInstanceExpertEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectInstanceExpertEntity> builder)
        {
            builder
                .ToTable("project_instance_expert")
                .HasKey(x => new
                {
                    x.InstanceId,
                    x.PersonId,
                });

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property(x => x.PersonId)
                .HasColumnName("person_id");

            builder
                .Property(x => x.OrganizationId)
                .HasColumnName("org_id")
                .HasConversion<OrganizationIdValueConverter>();

            builder
                .Property(x => x.OrganizationName)
                .HasColumnName("org_name");
        }
    }
}
