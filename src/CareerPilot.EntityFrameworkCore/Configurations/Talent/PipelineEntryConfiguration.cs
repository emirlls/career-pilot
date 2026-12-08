using CareerPilot.Constants;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Talent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Talent;

public class PipelineEntryConfiguration : IEntityTypeConfiguration<PipelineEntry>
{
    public void Configure(EntityTypeBuilder<PipelineEntry> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.PipelineEntries, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(e => e.Stage).HasConversion<string>().HasMaxLength(TalentConstants.StatusMaxLength).IsRequired();

        builder.HasMany(e => e.StageChanges).WithOne().HasForeignKey(c => c.PipelineEntryId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Candidate>().WithMany().HasForeignKey(e => e.CandidateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Job>().WithMany().HasForeignKey(e => e.JobId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => new { e.CandidateId, e.JobId }).IsUnique();
        builder.HasIndex(e => new { e.JobId, e.Stage });
    }
}
