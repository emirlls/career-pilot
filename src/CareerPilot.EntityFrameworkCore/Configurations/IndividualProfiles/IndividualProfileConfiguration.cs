using CareerPilot.Constants;
using CareerPilot.Entities.IndividualProfiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.IndividualProfiles;

public class IndividualProfileConfiguration : IEntityTypeConfiguration<IndividualProfile>
{
    public void Configure(EntityTypeBuilder<IndividualProfile> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.IndividualProfiles, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(p => p.FirstName).IsRequired().HasMaxLength(IndividualProfileConstants.FirstNameMaxLength);
        builder.Property(p => p.LastName).IsRequired().HasMaxLength(IndividualProfileConstants.LastNameMaxLength);
        builder.Property(p => p.Headline).HasMaxLength(IndividualProfileConstants.HeadlineMaxLength);
        builder.Property(p => p.Location).HasMaxLength(IndividualProfileConstants.LocationMaxLength);
        builder.Property(p => p.Summary).HasMaxLength(IndividualProfileConstants.SummaryMaxLength);
        builder.Property(p => p.CareerGoal).HasMaxLength(IndividualProfileConstants.CareerGoalMaxLength);
        builder.Property(p => p.TargetPositionsJson).IsRequired().HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(p => p.PreferredLocationsJson).IsRequired().HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(p => p.WorkModesJson).IsRequired().HasColumnType(DatabaseConstants.TextColumnType);
        builder.Property(p => p.EmploymentTypesJson).IsRequired().HasColumnType(DatabaseConstants.TextColumnType);

        builder.HasMany(p => p.Experiences).WithOne().HasForeignKey(e => e.IndividualProfileId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(p => p.Education).WithOne().HasForeignKey(e => e.IndividualProfileId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(p => p.Skills).WithOne().HasForeignKey(s => s.IndividualProfileId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(p => p.Languages).WithOne().HasForeignKey(l => l.IndividualProfileId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(p => p.Certifications).WithOne().HasForeignKey(c => c.IndividualProfileId).IsRequired().OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.UserId).IsUnique();
    }
}
