using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class ProjectProgramConfiguration : IEntityTypeConfiguration<ThematicGroup>
    {
        public void Configure(EntityTypeBuilder<ThematicGroup> builder)
        {
            builder
                .ToTable("project_program")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<ThematicGroupIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.ProjectId)
                .HasColumnName("project_id")
                .HasConversion<ProjectIdValueConverter>();

            builder
                .Property(x => x.ProgramId)
                .HasColumnName("program_id")
                .HasConversion<ProgramIdValueConverter>();

            builder
                .HasOne(x => x.Program)
                .WithMany()
                .HasForeignKey(x => x.ProgramId);

            builder
                .Property(x => x.IsMain)
                .HasColumnName("is_main");

            builder
                .Property(x => x.ShortTitle)
                .HasColumnName("short_title");

            builder
                .Property(x => x.TitleForDiploma)
                .HasColumnName("title_for_diploma");

            builder
                .Property(x => x.Level)
                .HasColumnName("level")
                .HasMaxLength(ProjectLevel.DB_FIELD_MAX_LENGTH)
                .HasConversion<ProjectLevelValueConverter>();

            builder
                .Property(x => x.Category)
                .HasColumnName("category")
                .HasMaxLength(ProjectCategory.DB_FIELD_MAX_LENGTH)
                .HasConversion<ProjectCategoryValueConverter>();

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
                .Property(x => x.Competences)
                .HasColumnName("competences");

            builder
                .Property(x => x.Resources)
                .HasColumnName("resources")
                .HasField("resources")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasConversion(
                    x => JsonSerializer.Serialize(x, jsonSerializerOptions),
                    x => JsonSerializer.Deserialize<IEnumerable<ProjectResource>>(x, jsonSerializerOptions) ?? Array.Empty<ProjectResource>(),
                    projectResourceValueComparer
                );

            builder
                .Property(x => x.CompetencyBasedRoles)
                .HasColumnName("roles")
                .HasField("competencyBasedRoles")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasConversion(
                    x => JsonSerializer.Serialize(x, jsonSerializerOptions),
                    x => JsonSerializer.Deserialize<IEnumerable<string>>(x, jsonSerializerOptions) ?? Array.Empty<string>(),
                    projectCompetencyBasedRoleValueComparer
                );

            builder
                .Property<DateTime>(HiddenEntityField.CREATED_AT)
                .HasColumnName("created_at");

            builder
                .Property<DateTime?>(HiddenEntityField.UPDATED_AT)
                .HasColumnName("updated_at");
        }

        private readonly JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        private readonly ValueComparer<IEnumerable<string>> projectCompetencyBasedRoleValueComparer = new(
            (x1, x2) => x1 == null ? x2 == null : (x2 != null && x1.SequenceEqual(x2)),
            x => x.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            x => x.ToList()
        );

        private readonly ValueComparer<IEnumerable<ProjectResource>> projectResourceValueComparer = new(
            (x1, x2) => x1 == null ? x2 == null : (x2 != null && x1.SequenceEqual(x2)),
            x => x.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            x => x.ToList()
        );
    }
}
