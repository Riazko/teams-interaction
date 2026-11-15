using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Converters;
using TeamProject.Domain.ValueObjects.Iteration;

namespace TeamProject.App.Infrastructure.DB.Data.Configuration
{
    internal class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public const string PROPERTY_SPECIAL_LOCATION = "specialLocation";
        public const string PROPERTY_SPECIAL_TYPE = "specialType";
        public const string PROPERTY_ITERATION_ID_RESULTS = "iterationId";
        public const string PROPERTY_ITERATION_ID_APPLICATIONS = "iterationDataId";

        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder
                .ToTable("pe_document")
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion<DocumentIdValueConverter>()
                .ValueGeneratedNever();

            builder
                .Property(x => x.OldId)
                .HasColumnName("bkp_id");

            builder
                .Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder
                .Property(x => x.CreatorId)
                .HasColumnName("creator_id")
                .HasConversion<UserGuidValueConverter>();

            builder
                .Property<bool>(HiddenEntityField.IS_DELETED)
                .HasColumnName("deleted");

            builder
                .Property(x => x.Title)
                .HasColumnName("title");

            builder
                .Property(x => x.Description)
                .HasColumnName("description");

            builder
                .Property(x => x.Filename)
                .HasColumnName("filename");

            builder
                .Property(x => x.Link)
                .HasColumnName("link");

            builder
                .Property(x => x.IsDirectory)
                .HasColumnName("is_dir");

            builder
                .Property(x => x.InstanceId)
                .HasColumnName("instance_id")
                .HasConversion<InstanceIdValueConverter>();

            builder
                .Property(x => x.ParentId)
                .HasColumnName("parent_id")
                .HasConversion<DocumentIdValueConverter>();

            builder
                .Property<IterationId>(PROPERTY_ITERATION_ID_RESULTS)
                .HasColumnName("iteration_id")
                .HasConversion<IterationIdValueConverter>();

            builder
                .Property<IterationId>(PROPERTY_ITERATION_ID_APPLICATIONS)
                .HasColumnName("iteration_data_id")
                .HasConversion<IterationIdValueConverter>();

            builder
                .Property<string?>(PROPERTY_SPECIAL_TYPE)
                .HasColumnName("type");

            builder
                .Property<string?>(PROPERTY_SPECIAL_LOCATION)
                .HasColumnName("spec_location");

            builder
                .HasQueryFilter(x => !EF.Property<bool>(x, HiddenEntityField.IS_DELETED));
        }
    }
}
