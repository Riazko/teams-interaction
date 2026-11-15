using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class EstimationFromCuratorToStudentConfiguration : IEntityTypeConfiguration<EstimationFromCuratorToStudent>
    {
        public void Configure(EntityTypeBuilder<EstimationFromCuratorToStudent> builder)
        {
            builder
                .ToTable("pe_estimation_curator2student")
                .HasKey("id");

            builder
                .Property("id")
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property(x => x.IterationId)
                .HasColumnName("iteration_id")
                .HasConversion<IterationIdValueConverter>();

            builder
                .Property(x => x.StudentId)
                .HasColumnName("student_id")
                .HasConversion<StudentIdValueConverter>();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.Score)
                .HasColumnName("score");

            builder
                .Property(x => x.Comment)
                .HasColumnName("comment");
        }
    }
}
