using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class TaskAttachmentConfiguration : IEntityTypeConfiguration<TaskAttachmentEntity>
    {
        public void Configure(EntityTypeBuilder<TaskAttachmentEntity> builder)
        {
            builder
                .ToTable("pe_task_attachment")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id");

            builder
                .Property(x => x.TaskId)
                .HasColumnName("task_id")
                .HasConversion<TaskIdValueConverter>();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.Filename)
                .HasColumnName("filename");

            builder
                .Property<DateTime?>(HiddenEntityField.DELETED_AT)
                .HasColumnName("deleted_at")
                .IsRequired(false);
        }
    }
}
