using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Projects.Domain.Entities;

namespace TeamProject.Projects.Infrastructure.DB.EntityConfiguration
{
    internal class ProjectExtraProgramConfiguration : IEntityTypeConfiguration<ProjectExtraProgramEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectExtraProgramEntity> builder)
        {
            builder
                .ToTable("project_extra_program")
                .HasKey(x => new { x.ProjectId, x.ProgramId });

            builder
                .Property(x => x.ProjectId)
                .HasColumnName("project_id")
                .HasConversion<ProjectIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.ProgramId)
                .HasColumnName("program_id")
                .ValueGeneratedNever();

            builder
                .Property(x => x.Code)
                .HasColumnName("code");

            builder
                .Property(x => x.Name)
                .HasColumnName("name");
        }
    }
}
