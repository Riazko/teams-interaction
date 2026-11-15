using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Users.Data.Entities;

namespace TeamProject.Modules.Users.Data.EntitiesConfiguration
{
    internal class SystemUserEntityConfiguration : IEntityTypeConfiguration<SystemUserEntity>
    {
        public void Configure(EntityTypeBuilder<SystemUserEntity> builder)
        {
            builder
                .ToTable("sys_user")
                .HasKey(x => x.Username);

            builder
                .Property(x => x.Username)
                .HasColumnName("username")
                .ValueGeneratedNever();

            builder
                .Property(x => x.PasswordHash)
                .HasColumnName("password_hash");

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
