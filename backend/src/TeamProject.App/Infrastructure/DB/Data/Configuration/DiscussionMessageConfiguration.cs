using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class DiscussionMessageConfiguration : IEntityTypeConfiguration<DiscussionMessage>
    {
        public void Configure(EntityTypeBuilder<DiscussionMessage> builder)
        {
            builder
                .ToTable("pe_message")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property<bool>(HiddenEntityField.IS_DELETED)
                .HasColumnName("deleted");

            builder
                .Property(x => x.ParentId)
                .HasColumnName("parent_id");

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.Message)
                .HasColumnName("message");

            builder
                .HasQueryFilter(x => !EF.Property<bool>(x, HiddenEntityField.IS_DELETED));
        }
    }
}
