using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Infrastructure.Orleans.Storage;

namespace TeamProject.Modules.Companies.Data
{
    internal class CompanyEntityConfiguration : IEntityTypeConfiguration<CompanyEntity>
    {
        public void Configure(EntityTypeBuilder<CompanyEntity> builder)
        {
            builder
                .ToTable("organization")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<OrganizationIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.Inn)
                .HasColumnName("inn")
                .HasConversion(x => x.Value, x => new INN(x));

            builder
                .Property(x => x.DisplayedName)
                .HasColumnName("title")
                .HasConversion<OrganizationNameValueConverter>();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.UpdatedAt)
                .HasColumnName("updated_at");

            builder
                .Property(x => x.Version)
                .HasColumnName("row_version")
                .HasConversion<EntityVersionValueConverter>();
        }
    }
}
