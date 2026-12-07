using CareerPilot.Constants;
using CareerPilot.Entities.JobApplications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.JobApplications;

public class JobApplicationStageHistoryConfiguration : IEntityTypeConfiguration<JobApplicationStageHistory>
{
    public void Configure(EntityTypeBuilder<JobApplicationStageHistory> builder)
    {
        builder.ToTable(
            CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.JobApplicationStageHistories,
            CareerPilotDbProperties.DbSchema
        );
        builder.ConfigureByConvention();

        builder.Property(h => h.Stage).HasConversion<string>().HasMaxLength(JobApplicationConstants.StageMaxLength).IsRequired();
        builder.Property(h => h.Note).HasMaxLength(JobApplicationConstants.NotesMaxLength);

        builder.HasIndex(h => new { h.JobApplicationId, h.ChangedAt });
    }
}
