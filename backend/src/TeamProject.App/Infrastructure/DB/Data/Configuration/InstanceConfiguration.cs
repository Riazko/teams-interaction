using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Showcase;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class InstanceConfiguration : IEntityTypeConfiguration<ProjectInstance>
    {
        public void Configure(EntityTypeBuilder<ProjectInstance> builder)
        {
            builder
                .ToTable("project_instance")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<InstanceIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.ProjectId)
                .HasColumnName("project_id")
                .HasConversion<ProjectIdValueConverter>();

            builder
                .Property(x => x.Number)
                .HasColumnName("number")
                .HasConversion<InstanceNumberValueConverter>();

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.EduYear)
                .HasColumnName("edu_year")
                .HasConversion<EduYearValueConverter>();

            builder
                .Property(x => x.EduTerm)
                .HasColumnName("edu_term")
                .HasConversion<EduTermValueConverter>();

            builder
                .Property(x => x.Kind)
                .HasColumnName("kind")
                .HasConversion<ProjectKindValueConverter>();

            builder
                .Property(x => x.MainThematicGroupId)
                .HasColumnName("main_project_program_id")
                .HasConversion<ThematicGroupIdValueConverter>();

            builder
                .Ignore(x => x.AdditionalThematicGroupIds);

            builder
                .Property("additionalThematicGroupIds")
                .HasColumnName("additional_project_program_ids")
                .IsRequired(false);

            builder
                .Property(x => x.GradingClosed)
                .HasColumnName("grading_closed")
                .HasDefaultValue(false);

            builder
                .Property(x => x.GradingClosedAt)
                .HasColumnName("grading_closed_at");

            builder
                .Property(x => x.Completed)
                .HasColumnName("completed")
                .HasDefaultValue(false);

            builder
                .Property(x => x.CompletedAt)
                .HasColumnName("completed_at");

            builder
                .Property(x => x.StudentsLocked)
                .HasColumnName("students_locked");

            builder
                .Property(x => x.ExpertsScore)
                .HasColumnName("experts_score");

            builder
                .Property(x => x.ClosedWithoutDefence)
                .HasColumnName("closed_without_defence")
                .HasDefaultValue(false);

            builder
                .Property(x => x.DifficultyLevel)
                .HasColumnName("difficulty_level")
                .HasConversion<ProjectLevelValueConverter>();

            builder
                .Property(x => x.GitLabGroupId)
                .HasColumnName("gitlab_group_id")
                .HasConversion<GitLabGroupIdValueConverter>();

            builder
                .Property(x => x.ProjectTitleForSite)
                .HasColumnName("project_title_for_site");

            builder
                .Property(x => x.ProjectGoalForSite)
                .HasColumnName("project_goal_for_site");

            builder
                .Property(x => x.ProjectResultForSite)
                .HasColumnName("project_result_for_site");

            builder
                .Property(x => x.MainImageIdForSite)
                .HasColumnName("main_image_id_for_site")
                .HasConversion<DocumentIdValueConverter>();

            builder
                .Ignore(x => x.MainImageForSite);

            builder
                .Property("imageIdsForSite")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasColumnName("image_ids_for_site");

            builder
                .Ignore(x => x.ImageIdsForSite)
                .Ignore(x => x.ImagesForSite);

            builder
                .Property(x => x.StudentsFeedback)
                .HasColumnName("students_feedback");

            builder
                .Property(x => x.CuratorFeedback)
                .HasColumnName("curator_feedback");

            builder
                .Property(x => x.ProgramHeadFeedback)
                .HasColumnName("program_head_feedback");

            builder
                .Property(x => x.AdminFeedback)
                .HasColumnName("admin_feedback");

            builder
                .Property(x => x.RecommendedByStudents)
                .HasColumnName("recommended_by_students");

            builder
                .Property(x => x.RecommendedByCurator)
                .HasColumnName("recommended_by_curator");

            builder
                .Property(x => x.RecommendedByProgramHead)
                .HasColumnName("recommended_by_program_head");

            builder
                .Property(x => x.RecommendedByAdmin)
                .HasColumnName("recommended_by_admin");

            builder
                .Property(x => x.ApprovedByCurator)
                .HasColumnName("approved_by_curator");

            builder
                .Property(x => x.SentToCustomer)
                .HasColumnName("sent_to_customer");

            builder
                .Property(x => x.SentToCustomerAt)
                .HasColumnName("sent_to_customer_at")
                .HasColumnType("date")
                .HasConversion<DateOnlyValueConverter>();

            builder
                .Property(x => x.AutoPublished)
                .HasColumnName("auto_published");

            builder
                .Property(x => x.SitePublishedAt)
                .HasColumnName("site_published_at")
                .HasColumnType("date")
                .HasConversion<DateOnlyValueConverter>();

            builder
                .Property(x => x.SelectedShowcases)
                .HasColumnName("selected_showcases")
                .HasConversion<EnumToNumberConverter<ShowcaseType, int>>();

            builder
                .Property(x => x.ProgramHeadHasBeenNotified)
                .HasColumnName("program_head_has_been_notified");

            // one-to-one

            builder
                .HasOne(x => x.Protocol)
                .WithOne()
                .HasForeignKey<ProjectInstanceProtocolEntity>(x => x.InstanceId)
                .IsRequired(false);

            builder
                .HasOne(x => x.Publication)
                .WithOne()
                .HasForeignKey<ProjectInstancePublicationEntity>(x => x.InstanceId)
                .IsRequired(false);

            builder
                .HasOne(x => x.PermissionToPublish)
                .WithOne()
                .HasForeignKey<ProjectInstancePermissionToPublish>(x => x.InstanceId)
                .IsRequired(false);

            // one-to-many

            builder
                .HasOne(x => x.Project)
                .WithMany()
                .HasForeignKey(x => x.ProjectId)
                .IsRequired();

            // many-to-one

            builder
                .HasMany(x => x.Iterations)
                .WithOne()
                .HasForeignKey(x => x.InstanceId)
                .IsRequired();

            builder
                .HasMany(x => x.Documents)
                .WithOne()
                .HasForeignKey(x => x.InstanceId)
                .IsRequired();

            builder
                //.HasMany<Participant>("students")
                .HasMany(x => x.Students)
                .WithOne()
                .HasForeignKey(x => x.InstanceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasMany(x => x.Subgroups)
                .WithOne()
                .HasForeignKey(x => x.InstanceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasMany(x => x.Experts)
                .WithOne()
                .HasForeignKey(x => x.InstanceId)
                .IsRequired();

            builder
                .HasMany(x => x.InvitedExperts)
                .WithOne()
                .HasForeignKey(x => x.InstanceId)
                .IsRequired();
        }

        private readonly ValueComparer<HashSet<DocumentId>> documentIdSetValueComparer = new(
            (c1, c2) => (c1 == null && c2 == null) || (c1 != null && c2 != null && c1.SequenceEqual(c2)),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToHashSet());
    }
}
