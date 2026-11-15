using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    public class ProjectInstanceFeedbackForStudentConfiguration : IEntityTypeConfiguration<ProjectInstanceFeedbackForStudent>
    {
        public void Configure(EntityTypeBuilder<ProjectInstanceFeedbackForStudent> builder)
        {
            builder
                .ToTable("project_instance_feedback_for_student")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();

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
                .Property(x => x.StudentId)
                .HasColumnName("student_id")
                .HasConversion<StudentIdValueConverter>();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.AuthorRoleId)
                .HasColumnName("author_role_id")
                .HasColumnType("int")
                .HasConversion<EnumToNumberConverter<UserRoleInProject, int>>();

            builder
                .Property(x => x.Feedback)
                .HasColumnName("feedback");

            builder
                .Property(x => x.Stars)
                .HasColumnName("stars");

            builder
                .Property(x => x.EmploymentPotential)
                .HasColumnName("employment_potential_id")
                .HasColumnType("int")
                .HasConversion<EnumToNumberConverter<EmploymentPotential, int>>();
        }
    }
}
