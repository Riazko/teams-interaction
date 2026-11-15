using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    public class ProjectInstanceProtectionFeedbackConfiguration : IEntityTypeConfiguration<ProjectInstanceProtectionFeedback>
    {
        public void Configure(EntityTypeBuilder<ProjectInstanceProtectionFeedback> builder)
        {
            builder
                .ToTable("project_instance_protection_feedback")
                .HasKey(x => new { x.InstanceId, x.CreatorId });

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.RoleId)
                .HasColumnName("role_id")
                .HasColumnType("int")
                .HasConversion<EnumToNumberConverter<UserRoleInProject, int>>();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.Score)
                .HasColumnName("score");

            builder
                .Property(x => x.Stars)
                .HasColumnName("stars");

            builder
                .Property(x => x.Feedback)
                .HasColumnName("feedback");

            builder
                .Property(x => x.AllowToPublish)
                .HasColumnName("allow_to_publish");

            builder
                .Property(x => x.IsPartner)
                .HasColumnName("is_partner");
        }
    }
}
