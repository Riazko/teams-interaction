using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class CalendarEventConfiguration : IEntityTypeConfiguration<CalendarEvent>
    {
        public void Configure(EntityTypeBuilder<CalendarEvent> builder)
        {
            builder
                .ToTable("pe_event")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<MeetingIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property<DateTime>(HiddenEntityField.CREATED_AT)
                .HasColumnName("created_at");

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property<bool>(HiddenEntityField.IS_DELETED)
                .HasColumnName("deleted");

            builder
                .Property(x => x.Title)
                .HasColumnName("title");

            builder
                .Property(x => x.Description)
                .HasColumnName("fulltext");

            builder
                .Property(x => x.BeginDate)
                .HasColumnName("begin_date")
                .HasColumnType("date")
                .HasConversion<DateOnlyValueConverter>();

            builder
                .Property(x => x.BeginTime)
                .HasColumnName("begin_time")
                .HasColumnType("time")
                .HasConversion<TimeOnlyValueConverter>();

            builder
                .Property(x => x.EndDate)
                .HasColumnName("end_date")
                .HasColumnType("date")
                .HasConversion<DateOnlyValueConverter>();

            builder
                .Property(x => x.EndTime)
                .HasColumnName("end_time")
                .HasColumnType("time")
                .HasConversion<TimeOnlyValueConverter>();

            builder
                .Property(x => x.Location)
                .HasColumnName("location");

            builder
                .Property(x => x.ParticipantIds)
                .HasColumnName("participant_ids")
                .HasColumnType("uuid[]")
                .HasConversion(
                    vos => vos == null ? null : vos.Select(vo => vo.Value).ToArray(),
                    guids => guids == null ? new UserGuid[0] : guids.Select(id => new UserGuid(id)).ToArray()
                )
                .Metadata.SetValueComparer(new ValueComparer<UserGuid[]>(
                    (c1, c2) => c1 == null && c2 == null || c1 != null && c2 != null && c1.SequenceEqual(c2),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToArray()
                ));

            builder
                .HasQueryFilter(x => !EF.Property<bool>(x, HiddenEntityField.IS_DELETED));
        }
    }
}
