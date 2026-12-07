using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Documents;

public class ResumeParseConfiguration : IEntityTypeConfiguration<ResumeParse>
{
    public void Configure(EntityTypeBuilder<ResumeParse> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.ResumeParses, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(ResumeParseConstants.StatusMaxLength).IsRequired();
        builder.Property(p => p.ExtractedTextBlobName).IsRequired().HasMaxLength(ResumeParseConstants.ExtractedTextBlobNameMaxLength);
        builder.Property(p => p.ParsedResultJson).HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(p => p.ModelName).HasMaxLength(ResumeParseConstants.ModelNameMaxLength);
        builder.Property(p => p.PromptVersion).HasMaxLength(ResumeParseConstants.PromptVersionMaxLength);
        builder.Property(p => p.FailureCode).HasMaxLength(ResumeParseConstants.FailureCodeMaxLength);
        builder.Property(p => p.ProfileAppliedFieldsJson).IsRequired().HasMaxLength(ResumeParseConstants.AppliedFieldsJsonMaxLength);

        builder.HasOne<ResumeDocument>().WithMany().HasForeignKey(p => p.ResumeDocumentId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.ResumeDocumentId, p.Version }).IsUnique();
        builder.HasIndex(p => new { p.Status, p.NextAttemptAt });
        builder.HasIndex(p => new { p.UserId, p.ResumeDocumentId });
    }
}
