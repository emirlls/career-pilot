using CareerPilot.Constants;
using CareerPilot.Entities.IndividualProfiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.IndividualProfiles;

public class ProfileLanguageConfiguration : IEntityTypeConfiguration<ProfileLanguage>
{
    public void Configure(EntityTypeBuilder<ProfileLanguage> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.IndividualProfileLanguages, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(x => x.Name).IsRequired().HasMaxLength(IndividualProfileConstants.LanguageNameMaxLength);
        builder.Property(x => x.Level).HasMaxLength(IndividualProfileConstants.LanguageLevelMaxLength);

        builder.HasIndex(x => x.IndividualProfileId);
    }
}
