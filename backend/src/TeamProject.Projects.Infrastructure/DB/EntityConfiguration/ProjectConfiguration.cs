using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Projects.Domain.Entities;

namespace TeamProject.Projects.Infrastructure.DB.EntityConfiguration
{
    internal class ProjectConfiguration : IEntityTypeConfiguration<ProjectEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectEntity> builder)
        {
            builder
                .ToTable("project")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<ProjectIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.EduYear)
                .HasColumnName("edu_year")
                .HasConversion<EduYearValueConverter>();

            builder
                .Property(x => x.EduTerm)
                .HasColumnName("edu_term")
                .HasConversion<EduTermValueConverter>();

            builder
                .Property(x => x.Title)
                .HasColumnName("title");

            builder
                .Property(x => x.Description)
                .HasColumnName("description");

            builder
                .Property(x => x.Result)
                .HasColumnName("result");

            builder
                .Property(x => x.Criteria)
                .HasColumnName("criteria");

            builder
                .Property(x => x.Experts)
                .HasColumnName("experts");

            builder
                .Property(x => x.Goal)
                .HasColumnName("goal");

            builder
                .Property(x => x.Kind)
                .HasColumnName("kind")
                .HasConversion<ProjectKindValueConverter>();

            builder
                .Property(x => x.PassportNumber)
                .HasColumnName("passport_number")
                .HasConversion<ProjectPassportNumberValueConverter>();

            builder
                .Property(x => x.CustomerOrganizationId)
                .HasColumnName("customer_org_id")
                .HasConversion<OrganizationIdValueConverter>();

            builder
                .Property(x => x.CustomerOrganizationTitle)
                .HasColumnName("customer_org_name")
                .HasConversion<OrganizationNameValueConverter>();

            builder
                .Property(x => x.CustomerUserGuid)
                .HasColumnName("customer_user_guid")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.CustomerPersonName)
                .HasColumnName("customer_person_name");

            builder
                .Property(x => x.CustomerPersonEmail)
                .HasColumnName("customer_person_email")
                .HasConversion<EmailAddressValueConverter>();

            builder
                .Property(x => x.CustomerPersonPhone)
                .HasColumnName("customer_person_phone")
                .HasConversion<PhoneNumberValueConverter>();

            builder
                .Property(x => x.ExternalCuratorUserGuid)
                .HasColumnName("external_curator_person_guid")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.Attachments)
                .HasColumnName("attachments")
                .HasField("attachments")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasConversion(
                    x => JsonSerializer.Serialize(x, jsonSerializerOptions),
                    x => JsonSerializer.Deserialize<IReadOnlyCollection<ProjectAttachmentEntity>>(x, jsonSerializerOptions) ?? Array.Empty<ProjectAttachmentEntity>(),
                    projectAttachmentValueComparer
                );

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.UpdatedAt)
                .HasColumnName("updated_at");

            builder
                .Property(x => x.IsDigital)
                .HasColumnName("is_digital");

            builder
                .Property(x => x.IsSocial)
                .HasColumnName("is_social");

            builder
                .Property(x => x.IsUmnots)
                .HasColumnName("is_umnots");

            builder
                .Property(x => x.IsDevelopment)
                .HasColumnName("is_development");

            builder
                .HasMany(x => x.ThematicGroups)
                .WithOne()
                .HasForeignKey(x => x.ProjectId);

            builder
                .HasMany(x => x.ProjectExperts)
                .WithOne()
                .HasForeignKey(x => x.ProjectId);

            builder
                .HasOne(x => x.ExtraProgram)
                .WithOne()
                .HasForeignKey<ProjectExtraProgramEntity>(x => x.ProjectId);
        }

        private readonly JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        private readonly ValueComparer<IReadOnlyCollection<ProjectAttachmentEntity>> projectAttachmentValueComparer = new(
            (x1, x2) => x1 == null ? x2 == null : (x2 != null && x1.SequenceEqual(x2)),
            x => x.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            x => x.ToList()
        );
    }
}
