using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class ParticipantConfiguration : IEntityTypeConfiguration<Participant>
    {
        public void Configure(EntityTypeBuilder<Participant> builder)
        {
            builder
                .ToTable("pe_member")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<ParticipantIdValueConverter>()
                .ValueGeneratedOnAdd();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property(x => x.ThematicGroupId)
                .HasColumnName("tgroup_id")
                .HasConversion<ThematicGroupIdValueConverter>();

            builder
                .Property(x => x.SubgroupId)
                .HasColumnName("project_id")
                .HasConversion<SubgroupIdValueConverter>();

            builder
                .Property<bool>(HiddenEntityField.IS_DELETED)
                .HasColumnName("deleted")
                .HasDefaultValue(false);

            builder
                .Property(x => x.UserGuid)
                .HasColumnName("user_guid")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.StudentId)
                .HasColumnName("student_uuid")
                .HasConversion<StudentIdValueConverter>();

            builder
                .Property(x => x.GroupId)
                .HasColumnName("group_uuid")
                .HasConversion<GroupIdValueConverter>();

            builder
                .Property(x => x.GroupName)
                .HasColumnName("group_name");

            builder
                .Property(x => x.RunpId)
                .HasColumnName("runp_uuid");

            builder
                .Property(x => x.Role)
                .HasColumnName("role")
                .HasMaxLength(50);

            builder
                .Property(x => x.CompetencyBasedRole)
                .HasColumnName("competency_based_role")
                .HasMaxLength(150);

            builder
                .HasQueryFilter(x => !EF.Property<bool>(x, HiddenEntityField.IS_DELETED));
        }
    }
}
