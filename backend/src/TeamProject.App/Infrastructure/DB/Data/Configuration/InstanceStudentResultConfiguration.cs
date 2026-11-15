using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class InstanceStudentResultConfiguration : IEntityTypeConfiguration<InstanceStudentResult>
    {
        public void Configure(EntityTypeBuilder<InstanceStudentResult> builder)
        {
            builder
                .ToTable("project_instance_student_result")
                .HasKey(x => new
                {
                    x.InstanceId,
                    x.StudentId,
                });

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.StudentId)
                .HasColumnName("student_id")
                .HasConversion<StudentIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.FinalScore)
                .HasColumnName("final_score")
                .HasColumnType("int2");

            builder
                .Property(x => x.Coefficient)
                .HasColumnName("coefficient")
                .HasColumnType("numeric(3, 2)");

            builder
                .Property(x => x.RetakedScore)
                .HasColumnName("retaked_score");

            builder
                .Property(x => x.RetakeComment)
                .HasColumnName("retake_comment");

            builder
                .Property(x => x.RetakeDate)
                .HasColumnName("retake_date");
        }
    }
}
