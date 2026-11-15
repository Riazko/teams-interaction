using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.Modules.Periods.Storage.Data.Entities
{
    internal class PeriodEntityConfiguration : IEntityTypeConfiguration<PeriodEntity>
    {
        public void Configure(EntityTypeBuilder<PeriodEntity> builder)
        {
            builder
                .ToTable("edu_period")
                .HasKey(x => new { x.EduYear, x.EduTerm });

            builder
                .Property(x => x.EduYear)
                .HasColumnName("edu_year")
                .HasConversion<EduYearValueConverter>()
                .IsRequired()
                .ValueGeneratedNever();

            builder
                .Property(x => x.EduTerm)
                .HasColumnName("edu_term")
                .HasConversion<EduTermValueConverter>()
                .IsRequired()
                .ValueGeneratedNever();

            builder
                .Property(x => x.IsCurrent)
                .HasColumnName("is_current")
                .HasDefaultValue(false);
        }
    }
}
