using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Talent;

public class CandidateNoteConfiguration : IEntityTypeConfiguration<CandidateNote>
{
    public void Configure(EntityTypeBuilder<CandidateNote> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.CandidateNotes, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(n => n.Content).IsRequired().HasMaxLength(TalentConstants.NoteContentMaxLength);

        builder.HasOne<Candidate>().WithMany().HasForeignKey(n => n.CandidateId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(n => new { n.CandidateId, n.CreationTime });
    }
}
