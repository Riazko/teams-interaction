using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    public class ProjectInstanceProtectionConfiguration : IEntityTypeConfiguration<ProjectInstanceProtection>
    {
        public void Configure(EntityTypeBuilder<ProjectInstanceProtection> builder)
        {
            builder
                .ToTable("project_instance_protection")
                .HasKey(x => x.InstanceId);

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.Date)
                .HasColumnName("protection_date")
                .HasConversion<DateOnlyValueConverter>()
                .HasColumnType("date");

            builder
                .Property(x => x.BeginTime)
                .HasColumnName("begin_time")
                .HasConversion<TimeOnlyValueConverter>()
                .HasColumnType("time");

            builder
                .Property(x => x.EndTime)
                .HasColumnName("end_time")
                .HasConversion<TimeOnlyValueConverter>()
                .HasColumnType("time");

            builder
                .Property(x => x.Location)
                .HasColumnName("location");

            builder
                .Property(x => x.Comment)
                .HasColumnName("comment");

            builder
                .Property(x => x.Online)
                .HasColumnName("online")
                .HasDefaultValue(false);
        }
    }
}
