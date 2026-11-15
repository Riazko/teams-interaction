using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class ProjectInstanceResultExpertConfiguration : IEntityTypeConfiguration<ProjectInstanceResultExpertEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectInstanceResultExpertEntity> builder)
        {
            builder
                .ToTable("project_instance_result_expert")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id");

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property(x => x.Fullname)
                .HasColumnName("fullname");

            builder
                .Property(x => x.OrganizationName)
                .HasColumnName("organization_name");

            builder
                .Property(x => x.Position)
                .HasColumnName("position");

            builder
                .Property(x => x.Feedback)
                .HasColumnName("feedback");
        }
    }
}
