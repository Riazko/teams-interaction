using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    public class FeedbackFromStudentConfiguration : IEntityTypeConfiguration<FeedbackFromStudent>
    {
        public void Configure(EntityTypeBuilder<FeedbackFromStudent> builder)
        {
            builder
                .ToTable("feedback_from_student")
                .HasKey(x => new { x.InstanceId, x.CreatorId });

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.UpdatedAt)
                .HasColumnName("updated_at");

            builder
                .Property(x => x.CustomerScore)
                .HasColumnName("customer_score");

            builder
                .Property(x => x.EmploymentScore)
                .HasColumnName("employment_score");

            builder
                .Property(x => x.EmploymentComment)
                .HasColumnName("employment_comment");

            builder
                .Property(x => x.ProfessionalDevelopmentScore)
                .HasColumnName("professional_development_score");

            builder
                .Property(x => x.ProfessionalDevelopmentComment)
                .HasColumnName("professional_development_comment");

            builder
                .Property(x => x.CuratorScore)
                .HasColumnName("curator_score");

            builder
                .Property(x => x.CuratorComment)
                .HasColumnName("curator_comment");

            builder
                .Property(x => x.ProcessScore)
                .HasColumnName("process_score");

            builder
                .Property(x => x.ProcessComment)
                .HasColumnName("process_comment");

            builder
                .Property(x => x.Feedback)
                .HasColumnName("feedback");
        }
    }
}
