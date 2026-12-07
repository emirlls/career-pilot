using CareerPilot.Constants;
using CareerPilot.Entities.Profiles;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Profiles;

public sealed class IndividualProfileConfiguration : IEntityTypeConfiguration<IndividualProfile>
{
    public void Configure(EntityTypeBuilder<IndividualProfile> builder)
    {
        builder.ToTable(DatabaseConstants.Tables.IndividualProfiles, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();
        builder.Property(profile => profile.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(profile => profile.LastName).IsRequired().HasMaxLength(100);
        builder.Property(profile => profile.Headline).HasMaxLength(300);
        builder.Property(profile => profile.Location).HasMaxLength(120);
        builder.Property(profile => profile.Summary).HasMaxLength(2000);
        builder.Property(profile => profile.CareerGoal).HasMaxLength(500);
        builder.Property(profile => profile.WorkPreference).HasMaxLength(80);
        builder.HasIndex(profile => profile.UserId).IsUnique();
    }
}
