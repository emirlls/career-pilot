using CareerPilot.Constants;
using CareerPilot.Entities.CareerNotes;
using CareerPilot.Entities.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.CareerNotes;

public class CareerNoteConfiguration : IEntityTypeConfiguration<CareerNote>
{
    public void Configure(EntityTypeBuilder<CareerNote> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.CareerNotes, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(n => n.Title).IsRequired().HasMaxLength(CareerNoteConstants.TitleMaxLength);
        builder.Property(n => n.Content).IsRequired().HasMaxLength(CareerNoteConstants.ContentMaxLength);

        builder.HasOne<Job>().WithMany().HasForeignKey(n => n.JobId).OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(n => new { n.UserId, n.CreationTime });
        builder.HasIndex(n => n.JobId);
    }
}
