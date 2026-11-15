using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Projects.Domain.Entities;

namespace TeamProject.Projects.Infrastructure.DB.EntityConfiguration
{
    internal class ProjectExpertConfiguration : IEntityTypeConfiguration<ProjectExpertEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectExpertEntity> builder)
        {
            builder
                .ToTable("project_expert")
                .HasKey(x => new { x.ProjectId, x.PersonId });

            builder
                .Property(x => x.ProjectId)
                .HasColumnName("project_id")
                .ValueGeneratedNever();

            builder
                .Property(x => x.PersonId)
                .HasColumnName("person_id")
                .HasConversion<UserGuidValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.PersonName)
                .HasColumnName("person_name");

            builder
                .Property(x => x.OrganizationId)
                .HasColumnName("org_id")
                .HasConversion<OrganizationIdValueConverter>();

            builder
                .Property(x => x.OrganizationName)
                .HasColumnName("org_name")
                .HasConversion(x => x.Value, x => new OrganizationName(x));

            builder
                .Property(x => x.Email)
                .HasColumnName("email")
                .HasConversion<EmailAddressValueConverter>();

            builder
                .Property(x => x.Phone)
                .HasColumnName("phone")
                .HasConversion<PhoneNumberValueConverter>();
        }
    }
}
