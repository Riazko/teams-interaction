using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class TaskStateChangeConfiguration : IEntityTypeConfiguration<TaskStateChangeEntity>
    {
        public void Configure(EntityTypeBuilder<TaskStateChangeEntity> builder)
        {
            builder
                .ToTable("pe_task_status_change")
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
                .Property(x => x.Source)
                .HasColumnName("source")
                .HasConversion<TaskStateValueConverter>();

            builder
                .Property(x => x.Target)
                .HasColumnName("target")
                .HasConversion<TaskStateValueConverter>();
        }
    }
}
