using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Talent;

public class CandidateResumeConfiguration : IEntityTypeConfiguration<CandidateResume>
{
    public void Configure(EntityTypeBuilder<CandidateResume> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.CandidateResumes, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(r => r.FileName).IsRequired().HasMaxLength(ResumeDocumentConstants.FileNameMaxLength);
        builder.Property(r => r.ContentType).IsRequired().HasMaxLength(ResumeDocumentConstants.ContentTypeMaxLength);
        builder.Property(r => r.BlobName).IsRequired().HasMaxLength(ResumeDocumentConstants.BlobNameMaxLength);
        builder.Property(r => r.Sha256).IsRequired().HasMaxLength(ResumeDocumentConstants.Sha256Length);
        builder.Property(r => r.ParseStatus).HasConversion<string>().HasMaxLength(ResumeParseConstants.StatusMaxLength).IsRequired();
        builder.Property(r => r.ExtractedTextBlobName).HasMaxLength(ResumeParseConstants.ExtractedTextBlobNameMaxLength);
        builder.Property(r => r.ParsedResultJson).HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(r => r.ModelName).HasMaxLength(ResumeParseConstants.ModelNameMaxLength);
        builder.Property(r => r.PromptVersion).HasMaxLength(ResumeParseConstants.PromptVersionMaxLength);
        builder.Property(r => r.FailureCode).HasMaxLength(ResumeParseConstants.FailureCodeMaxLength);
        builder.Property(r => r.IndexStatus).HasConversion<string>().HasMaxLength(TalentConstants.StatusMaxLength).IsRequired();
        builder.Property(r => r.EmbeddingModel).HasMaxLength(JobMatchConstants.ModelNameMaxLength);
        builder.Property(r => r.IndexFailureCode).HasMaxLength(ResumeParseConstants.FailureCodeMaxLength);

        builder.HasOne<Candidate>().WithMany().HasForeignKey(r => r.CandidateId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.CandidateId, r.Version }).IsUnique();
        builder.HasIndex(r => new { r.ParseStatus, r.NextAttemptAt });
        builder.HasIndex(r => new { r.IndexStatus, r.IndexNextAttemptAt });
    }
}
