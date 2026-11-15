using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class ProjectInstanceExternalFeedbackConfiguration : IEntityTypeConfiguration<ProjectInstanceExternalFeedback>
    {
        public void Configure(EntityTypeBuilder<ProjectInstanceExternalFeedback> builder)
        {
            builder
                .ToTable("project_instance_external_feedback")
                .HasKey(x => x.InstanceId);

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.Role)
                .HasColumnName("role_id");

            builder
                .Property(x => x.PersonId)
                .HasColumnName("person_id");

            builder
                .Property(x => x.PersonName)
                .HasColumnName("person_name");

            builder
                .Property(x => x.JobPosition)
                .HasColumnName("job_position");

            builder
                .Property(x => x.OrganizationLogoUrl)
                .HasColumnName("org_logo_url");

            builder
                .Property(x => x.Feedback)
                .HasColumnName("feedback");

            builder
                .Property(x => x.UpdatedAt)
                .HasColumnName("updated_at");
        }
    }
}
