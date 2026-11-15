using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class SubgroupConfiguration : IEntityTypeConfiguration<Subgroup>
    {
        public void Configure(EntityTypeBuilder<Subgroup> builder)
        {
            builder
                .ToTable("pe_project")
                .HasKey(x => x.Id);

            builder
                .Property<bool>(HiddenEntityField.IS_DELETED)
                .HasColumnName("deleted");

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<SubgroupIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.EduYear)
                .HasColumnName("eduyear")
                .HasConversion<EduYearValueConverter>();

            builder
                .Property(x => x.EduTerm)
                .HasColumnName("semester")
                .HasConversion<EduTermValueConverter>();

            builder
                .Property(x => x.ProjectId)
                .HasColumnName("id_project_lkp")
                .HasConversion<ProjectIdValueConverter>();

            builder
                .Property(x => x.ThematicGroupId)
                .HasColumnName("id_program_lkp")
                .HasConversion<ThematicGroupIdValueConverter>();

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_guid")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.CuratorId)
                .HasColumnName("curator_guid")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.InstanceNumber)
                .HasColumnName("instance_number")
                .HasConversion<InstanceNumberValueConverter>();

            builder
                .Property(x => x.IsCompleted)
                .HasColumnName("completed");

            builder
                .Property(x => x.ExpertsScore)
                .HasColumnName("experts_score");

            builder
                .HasQueryFilter(x => !EF.Property<bool>(x, HiddenEntityField.IS_DELETED));
        }
    }
}
