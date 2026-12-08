using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Talent;

public class PipelineStageChangeConfiguration : IEntityTypeConfiguration<PipelineStageChange>
{
    public void Configure(EntityTypeBuilder<PipelineStageChange> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.PipelineStageChanges, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(c => c.Stage).HasConversion<string>().HasMaxLength(TalentConstants.StatusMaxLength).IsRequired();
        builder.Property(c => c.Note).HasMaxLength(TalentConstants.StageNoteMaxLength);

        builder.HasIndex(c => new { c.PipelineEntryId, c.ChangedAt });
    }
}
