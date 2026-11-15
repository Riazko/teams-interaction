using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Showcase.Data.Entities;

namespace TeamProject.Showcase.Data.EntityConfigurations
{
    internal class ShowcaseTypeEntityConfiguration : IEntityTypeConfiguration<ShowcaseSiteEntity>
    {
        public void Configure(EntityTypeBuilder<ShowcaseSiteEntity> builder)
        {
            builder
                .ToTable("showcase")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property(x => x.Completed)
                .HasColumnName("completed");

            builder
                .Property(x => x.Status)
                .HasColumnName("status");

            builder
                .Property(x => x.EduYear)
                .HasColumnName("edu_year")
                .HasConversion<EduYearValueConverter>();

            builder
                .Property(x => x.EduTerm)
                .HasColumnName("edu_term")
                .HasConversion<EduTermValueConverter>();

            builder
                .Property(x => x.ProjectId)
                .HasColumnName("project_id")
                .HasConversion<ProjectIdValueConverter>();

            builder
                .Property(x => x.ProjectTitle)
                .HasColumnName("project_title");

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
                .Property(x => x.CustomerOrganizationName)
                .HasColumnName("customer_org_name")
                .HasConversion<OrganizationNameValueConverter>();

            builder
                .Property("programsJson")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasColumnName("programs_json")
                .HasColumnType("jsonb");

            builder
                .Ignore(x => x.EduPrograms);

            builder
                .Property("expertsJson")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasColumnName("experts_json")
                .HasColumnType("jsonb");

            builder
                .Ignore(x => x.ExpertOrganizations);

            builder
                .Property(x => x.ImageId)
                .HasColumnName("image_id")
                .HasConversion<DocumentIdValueConverter>();

            builder
                .Property("extraProgram")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasColumnName("extra_program")
                .HasColumnType("jsonb");

            builder
                .Ignore(x => x.ExtraProgram);

            builder
                .Property(x => x.ExpertsScore)
                .HasColumnName("experts_score");

            builder
                .Property(x => x.HasExternalCurator)
                .HasColumnName("has_external_curator");

            builder
                .Property(x => x.DifficultyLevel)
                .HasColumnName("difficulty_level")
                .HasConversion<ProjectLevelValueConverter>();

            builder
                .Property(x => x.Showcases)
                .HasColumnName("showcases")
                .HasConversion<EnumToNumberConverter<ShowcaseType, int>>();

            builder
                .Property("programManagerIds")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasColumnName("program_manager_ids")
                .HasColumnType("uuid[]");

            builder
                .Ignore(x => x.ProgramManagerIds);

            builder
                .Property(x => x.UpdatedAt)
                .HasColumnName("updated_at");

            builder
                .Property(x => x.FullTextSearchData)
                .HasColumnName("full_text_search_data")
                .HasColumnType("tsvector")
                .HasComputedColumnSql("to_tsvector('russian', project_title)", stored: true);
        }
    }
}
