using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Users.Data.Entities;

namespace TeamProject.Modules.Users.Data.EntitiesConfiguration
{
    internal class UserEntityConfiguration : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            builder
                .ToTable("user")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder
                .Property(x => x.Account)
                .HasColumnName("username")
                .HasConversion<UsernameValueConverter>();

            builder
                .Property(x => x.UserGuid)
                .HasColumnName("person_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.FullName)
                .HasColumnName("fullname");

            builder
                .Property(x => x.PhoneNumber)
                .HasColumnName("phone")
                .HasConversion<PhoneNumberValueConverter>();

            builder
                .Property(x => x.EmailAddress)
                .HasColumnName("email")
                .HasConversion<EmailAddressValueConverter>();

            builder
                .Property(x => x.ExternalEmailAddress)
                .HasColumnName("external_email")
                .HasConversion<EmailAddressValueConverter>();

            builder
                .Property(x => x.AvatarFileName)
                .HasColumnName("photo");

            builder
                .Property(x => x.TeacherKey)
                .HasColumnName("tkey")
                .HasConversion<TeacherKeyValueConverter>();

            builder
                .Property(x => x.GitLabId)
                .HasColumnName("gitlab_user_id")
                .HasConversion<GitLabUserIdValueConverter>();

            builder
                .Property(x => x.IsExternal)
                .HasColumnName("is_external");

            builder
                .Property(x => x.Permissions)
                .HasColumnName("permissions")
                .HasConversion<EnumToNumberConverter<UserPermissions, int>>();

            builder
                .Property(x => x.AdvertClosedAt)
                .HasColumnName("advert_closed_at");

            builder
                .Property(x => x.BotModalClosedAt)
                .HasColumnName("bot_modal_closed_at");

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
