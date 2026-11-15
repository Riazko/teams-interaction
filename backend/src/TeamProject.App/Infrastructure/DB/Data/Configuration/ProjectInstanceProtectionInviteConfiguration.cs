using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    public class ProjectInstanceProtectionInviteConfiguration : IEntityTypeConfiguration<ProjectInstanceProtectionInvite>
    {
        public void Configure(EntityTypeBuilder<ProjectInstanceProtectionInvite> builder)
        {
            builder
                .ToTable("project_instance_protection_invite")
                .HasKey(x => new { x.InstanceId, x.InvitedUserId });

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.InvitedUserId)
                .HasColumnName("invited_user_guid")
                .HasConversion<UserGuidValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.InvitedUserRoleId)
                .HasColumnName("invited_user_role_id")
                .HasColumnType("int")
                .HasConversion<EnumToNumberConverter<UserRoleInProject, int>>();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.SentAt)
                .HasColumnName("sent_at");

            builder
                .Property(x => x.AcceptedAt)
                .HasColumnName("accepted_at");
        }
    }
}
