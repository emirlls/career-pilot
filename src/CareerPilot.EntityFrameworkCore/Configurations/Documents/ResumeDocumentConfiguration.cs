using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.EntityFrameworkCore.Configurations.Documents;

public sealed class ResumeDocumentConfiguration : IEntityTypeConfiguration<ResumeDocument>
{
    public void Configure(EntityTypeBuilder<ResumeDocument> builder)
    {
        builder.ToTable(DatabaseConstants.Tables.ResumeDocuments, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();
        builder.Property(document => document.FileName).IsRequired().HasMaxLength(255);
        builder.Property(document => document.ContentType).IsRequired().HasMaxLength(100);
        builder.Property(document => document.BlobName).IsRequired().HasMaxLength(100);
        builder.Property(document => document.Sha256).IsRequired().HasMaxLength(64);
        builder.Property(document => document.CurrentParseVersion).HasDefaultValue(0);
        builder.HasIndex(document => new { document.UserId, document.UploadedAt });
        builder.HasIndex(document => document.BlobName).IsUnique();
    }
}
