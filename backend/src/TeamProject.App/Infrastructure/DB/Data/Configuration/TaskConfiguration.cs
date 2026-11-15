using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class TaskConfiguration : IEntityTypeConfiguration<TaskEntity>
    {
        public void Configure(EntityTypeBuilder<TaskEntity> builder)
        {
            builder
                .ToTable("pe_task")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<TaskIdValueConverter>()
                .ValueGeneratedOnAdd();

            builder
                .Property<bool>(HiddenEntityField.IS_DELETED)
                .HasColumnName("deleted");

            builder
                .Property(x => x.IterationId)
                .HasColumnName("iteration_id")
                .HasConversion<IterationIdValueConverter>();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.Title)
                .HasColumnName("title");

            builder
                .Property(x => x.Description)
                .HasColumnName("description");

            builder
                .Property(x => x.ExecutorParticipantId)
                .HasColumnName("executor_id")
                .HasConversion<ParticipantIdValueConverter>();

            builder
                .Property(x => x.Deadline)
                .HasColumnName("end_date")
                .HasColumnType("date")
                .HasConversion<DateOnlyValueConverter>();

            builder
                .Property(x => x.Status)
                .HasColumnName("status")
                .HasConversion<TaskStateValueConverter>();

            builder
                .Property(x => x.Position)
                .HasColumnName("position");

            builder
                .Property(x => x.Key)
                .HasColumnName("key");

            builder
                .HasQueryFilter(x => !EF.Property<bool>(x, HiddenEntityField.IS_DELETED));
        }
    }
}
