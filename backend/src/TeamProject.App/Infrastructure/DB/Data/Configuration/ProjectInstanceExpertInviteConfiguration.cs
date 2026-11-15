using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class ProjectInstanceExpertInviteConfiguration : IEntityTypeConfiguration<ProjectInstanceExpertInviteEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectInstanceExpertInviteEntity> builder)
        {
            builder
                .ToTable("project_instance_expert_invite")
                .HasKey(x => new { x.InstanceId, x.UserId });

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property(x => x.UserId)
                .HasColumnName("user_id");

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.SentAt)
                .HasColumnName("sent_at");
        }
    }
}
