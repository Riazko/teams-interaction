using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.Modules.Protections.Storage.Data.Entities
{
    internal class ProtectionEntityConfiguration : IEntityTypeConfiguration<ProtectionEntity>
    {
        public void Configure(EntityTypeBuilder<ProtectionEntity> builder)
        {
            builder
                .ToTable("project_instance_protection")
                .HasKey(x => x.InstanceId);

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>()
                .ValueGeneratedNever()
                .IsRequired();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>()
                .IsRequired();

            builder
                .Property(x => x.Date)
                .HasColumnName("protection_date")
                .HasConversion<DateOnlyValueConverter>()
                .HasColumnType("date")
                .IsRequired();

            builder
                .Property(x => x.BeginTime)
                .HasColumnName("begin_time")
                .HasConversion<TimeOnlyValueConverter>()
                .HasColumnType("time")
                .IsRequired();

            builder
                .Property(x => x.EndTime)
                .HasColumnName("end_time")
                .HasConversion<TimeOnlyValueConverter>()
                .HasColumnType("time")
                .IsRequired();

            builder
                .Property(x => x.Location)
                .HasColumnName("location")
                .IsRequired();

            builder
                .Property(x => x.Comment)
                .HasColumnName("comment");

            builder
                .Property(x => x.Online)
                .HasColumnName("online")
                .HasDefaultValue(false)
                .IsRequired();
        }
    }
}
