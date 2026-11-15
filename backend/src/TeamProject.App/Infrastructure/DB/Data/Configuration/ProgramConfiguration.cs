using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class ProgramConfiguration : IEntityTypeConfiguration<EduProgram>
    {
        public void Configure(EntityTypeBuilder<EduProgram> builder)
        {
            builder
                .ToTable("program")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedNever()
                .HasConversion<ProgramIdValueConverter>();

            builder
                .Property(x => x.Title)
                .HasColumnName("title")
                .HasMaxLength(255);

            builder
                .Property(x => x.Code)
                .HasColumnName("code")
                .HasMaxLength(ProgramCode.DB_FIELD_MAX_LENGTH)
                .HasConversion<ProgramCodeValueConverter>();

            builder
                .Property(x => x.UUID)
                .HasColumnName("uuid")
                .HasMaxLength(32)
                .HasConversion<ProgramUuidValueConverter>();

            builder
                .Property(x => x.ManagerId)
                .HasColumnName("manager_id")
                .HasConversion<UserGuidValueConverter>();

            builder.Property(e => e.AssistantIds)
                .HasColumnName("assistant_ids")
                .HasColumnType("uuid[]")
                .HasConversion(
                    vos => vos == null ? null : vos.Select(vo => vo.Value).ToArray(),
                    guids => guids == null ? new UserGuid[0] : guids.Select(id => new UserGuid(id)).ToArray()
                )
                .Metadata.SetValueComparer(new ValueComparer<UserGuid[]>(
                    (c1, c2) => c1 == null && c2 == null || c1 != null && c2 != null && c1.SequenceEqual(c2),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToArray()
                ));

            builder
                .Property(x => x.HasAccessToGitLab)
                .HasColumnName("has_access_to_gitlab")
                .IsRequired()
                .HasDefaultValue(false);
        }
    }
}
