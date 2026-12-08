using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Talent;

public class CandidateEvaluationConfiguration : IEntityTypeConfiguration<CandidateEvaluation>
{
    public void Configure(EntityTypeBuilder<CandidateEvaluation> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.CandidateEvaluations, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(e => e.Recommendation).HasConversion<string>().HasMaxLength(TalentConstants.StatusMaxLength).IsRequired();
        builder.Property(e => e.Summary).IsRequired().HasMaxLength(TalentConstants.EvaluationSummaryMaxLength);
        builder.Property(e => e.CriteriaJson).IsRequired().HasMaxLength(TalentConstants.CriteriaJsonMaxLength);

        builder.HasOne<PipelineEntry>().WithMany().HasForeignKey(e => e.PipelineEntryId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => new { e.PipelineEntryId, e.EvaluatorUserId }).IsUnique();
        builder.HasIndex(e => e.CandidateId);
    }
}
