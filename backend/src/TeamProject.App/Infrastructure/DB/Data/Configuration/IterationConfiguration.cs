using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class IterationConfiguration : IEntityTypeConfiguration<Iteration>
    {
        public void Configure(EntityTypeBuilder<Iteration> builder)
        {
            builder
                .ToTable("pe_iteration")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<IterationIdValueConverter>()
                .ValueGeneratedOnAdd();

            builder
                .Property<bool>(HiddenEntityField.IS_DELETED)
                .HasColumnName("is_deleted");

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.Title)
                .HasColumnName("title");

            builder
                .Property(x => x.Description)
                .HasColumnName("description");

            builder
                .Property(x => x.Beginning)
                .HasColumnName("date_begin")
                .HasConversion<DateOnlyValueConverter>()
                .HasColumnType("date");

            builder
                .Property(x => x.Ending)
                .HasColumnName("date_end")
                .HasConversion<DateOnlyValueConverter>()
                .HasColumnType("date");

            builder
                .Property(x => x.GradingPeriodBeginning)
                .HasColumnName("grading_period_beginning")
                .HasConversion<DateOnlyValueConverter>()
                .HasColumnType("date");

            builder
                .Property(x => x.GradingPeriodEnding)
                .HasColumnName("grading_period_ending")
                .HasConversion<DateOnlyValueConverter>()
                .HasColumnType("date");

            builder
                .Property(x => x.PublishedAt)
                .HasColumnName("published");

            builder
                .Property(x => x.PublisherId)
                .HasColumnName("publisher_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.PublishedByRole)
                .HasColumnName("published_by_role");

            builder
                .Property(x => x.PublishedComment)
                .HasColumnName("publish_comment");

            builder
                .Property(x => x.ResultsFolderId)
                .HasColumnName("results_folder_id")
                .HasConversion<DocumentIdValueConverter>();

            builder
                .Property(x => x.AttachmentsFolderId)
                .HasColumnName("attachments_folder_id")
                .HasConversion<DocumentIdValueConverter>();

            builder
                .HasQueryFilter(x => !EF.Property<bool>(x, HiddenEntityField.IS_DELETED));
        }
    }
}
