using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Users.Data.Entities;

namespace TeamProject.Modules.Users.Data.EntitiesConfiguration
{
    internal class UserImpersonationEntityConfiguration : IEntityTypeConfiguration<UserImpersonationEntity>
    {
        public void Configure(EntityTypeBuilder<UserImpersonationEntity> builder)
        {
            builder
                .ToTable("user_impersonation")
                .HasNoKey();

            builder
                .Property(x => x.Payload)
                .HasColumnName("payload")
                .HasColumnType("jsonb");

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
