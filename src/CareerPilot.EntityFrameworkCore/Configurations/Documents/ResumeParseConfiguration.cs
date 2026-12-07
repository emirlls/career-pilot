using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Documents;

public sealed class ResumeParseConfiguration : IEntityTypeConfiguration<ResumeParse>
{
    public void Configure(EntityTypeBuilder<ResumeParse> builder)
    {
        builder.ToTable(DatabaseConstants.Tables.ResumeParses, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();
        builder.Property(parse => parse.Status).HasConversion<string>().HasMaxLength(24).IsRequired();
        builder.Property(parse => parse.ExtractedTextBlobName).HasMaxLength(100).IsRequired();
        builder.Property(parse => parse.ParsedResultJson).HasColumnType("text");
        builder.Property(parse => parse.ModelName).HasMaxLength(128);
        builder.Property(parse => parse.PromptVersion).HasMaxLength(64);
        builder.Property(parse => parse.FailureCode).HasMaxLength(128);
        builder.Property(parse => parse.ProfileAppliedFieldsJson).HasMaxLength(1000).HasDefaultValue("[]").IsRequired();
        builder.HasOne<ResumeDocument>()
            .WithMany()
            .HasForeignKey(parse => parse.ResumeDocumentId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(parse => new { parse.ResumeDocumentId, parse.Version }).IsUnique();
        builder.HasIndex(parse => new { parse.Status, parse.NextAttemptAt, parse.CreationTime });
        builder.HasIndex(parse => new { parse.UserId, parse.ResumeDocumentId, parse.Version });
    }
}
