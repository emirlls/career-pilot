using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Documents;

public class ResumeDocumentConfiguration : IEntityTypeConfiguration<ResumeDocument>
{
    public void Configure(EntityTypeBuilder<ResumeDocument> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.ResumeDocuments, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(d => d.FileName).IsRequired().HasMaxLength(ResumeDocumentConstants.FileNameMaxLength);
        builder.Property(d => d.ContentType).IsRequired().HasMaxLength(ResumeDocumentConstants.ContentTypeMaxLength);
        builder.Property(d => d.BlobName).IsRequired().HasMaxLength(ResumeDocumentConstants.BlobNameMaxLength);
        builder.Property(d => d.Sha256).IsRequired().HasMaxLength(ResumeDocumentConstants.Sha256Length);

        builder.HasIndex(d => d.BlobName).IsUnique();
        builder.HasIndex(d => new { d.UserId, d.UploadedAt });
        builder.HasIndex(d => d.UserId)
            .IsUnique()
            .HasFilter(DatabaseConstants.Filters.DefaultResumeDocument)
            .HasDatabaseName(DatabaseConstants.Indexes.UniqueDefaultResumeDocument);
    }
}
