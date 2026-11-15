using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder
                .ToTable("notification")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.Message)
                .HasColumnName("message");

            builder
                .Property(x => x.WorkspaceId)
                .HasColumnName("workspace_id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property(x => x.TypeId)
                .HasColumnName("type_id")
                .HasConversion<NotificationTypeValueConverter>();

            builder
                .Property(x => x.AdresseeId)
                .HasColumnName("addressee_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.SentAt)
                .HasColumnName("sent_at");
        }
    }
}
