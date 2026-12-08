using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Talent;

/// <summary>No foreign key to the candidate: the trail outlives the candidate's erasure.</summary>
public class TalentAuditEntryConfiguration : IEntityTypeConfiguration<TalentAuditEntry>
{
    public void Configure(EntityTypeBuilder<TalentAuditEntry> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.TalentAuditEntries, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(a => a.Action).HasConversion<string>().HasMaxLength(TalentConstants.AuditActionMaxLength).IsRequired();
        builder.Property(a => a.Details).HasMaxLength(TalentConstants.AuditDetailsMaxLength);

        builder.HasIndex(a => new { a.TenantId, a.CandidateId, a.OccurredAt });
    }
}
