using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Talent;

public class CandidateFitScoreConfiguration : IEntityTypeConfiguration<CandidateFitScore>
{
    public void Configure(EntityTypeBuilder<CandidateFitScore> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.CandidateFitScores, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(s => s.CriteriaHash).IsRequired().HasMaxLength(EmbeddingConstants.ContentHashLength);
        builder.Property(s => s.ScoringVersion).IsRequired().HasMaxLength(JobMatchConstants.ScoringVersionMaxLength);
        builder.Property(s => s.ResultJson).IsRequired().HasMaxLength(TalentConstants.FitScoreResultJsonMaxLength);

        // The score belongs to the pipeline entry and goes with it.
        builder.HasOne<PipelineEntry>().WithMany().HasForeignKey(s => s.PipelineEntryId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.PipelineEntryId).IsUnique();
        builder.HasIndex(s => s.JobId);
    }
}
