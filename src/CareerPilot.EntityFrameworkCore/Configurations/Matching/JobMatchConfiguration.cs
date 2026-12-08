using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Matching;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Matching;

public class JobMatchConfiguration : IEntityTypeConfiguration<JobMatch>
{
    public void Configure(EntityTypeBuilder<JobMatch> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.JobMatches, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(m => m.Status).HasConversion<string>().HasMaxLength(JobMatchConstants.StatusMaxLength).IsRequired();
        builder.Property(m => m.InputJson).HasColumnType(DatabaseConstants.TextColumnType).IsRequired();
        builder.Property(m => m.ResultJson).HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(m => m.ScoringVersion).IsRequired().HasMaxLength(JobMatchConstants.ScoringVersionMaxLength);
        builder.Property(m => m.EmbeddingModel).HasMaxLength(JobMatchConstants.ModelNameMaxLength);
        builder.Property(m => m.FailureCode).HasMaxLength(JobMatchConstants.FailureCodeMaxLength);

        builder.HasOne<ResumeDocument>().WithMany().HasForeignKey(m => m.ResumeDocumentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Job>().WithMany().HasForeignKey(m => m.JobId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => new { m.UserId, m.CreationTime });
        builder.HasIndex(m => new { m.Status, m.NextAttemptAt });
    }
}
