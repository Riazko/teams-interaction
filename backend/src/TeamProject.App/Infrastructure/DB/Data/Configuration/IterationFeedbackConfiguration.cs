using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class IterationFeedbackConfiguration : IEntityTypeConfiguration<IterationFeedbackEntity>
    {
        public void Configure(EntityTypeBuilder<IterationFeedbackEntity> builder)
        {
            builder
                .ToTable("iteration_feedback")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.IterationId)
                .HasColumnName("iteration_id")
                .HasConversion<IterationIdValueConverter>();

            builder
                .Property(x => x.Comment)
                .HasColumnName("comment");

            builder
                .Property(x => x.AuthorName)
                .HasColumnName("author_name");

            builder
                .Property(x => x.AuthorRole)
                .HasColumnName("author_role");
        }
    }
}
