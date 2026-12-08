using CareerPilot.Constants;
using CareerPilot.Entities.IndividualProfiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.IndividualProfiles;

public class ProfileExperienceConfiguration : IEntityTypeConfiguration<ProfileExperience>
{
    public void Configure(EntityTypeBuilder<ProfileExperience> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.IndividualProfileExperiences, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(x => x.Company).IsRequired().HasMaxLength(IndividualProfileConstants.CompanyMaxLength);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(IndividualProfileConstants.TitleMaxLength);
        builder.Property(x => x.StartDate).HasMaxLength(IndividualProfileConstants.DateMaxLength);
        builder.Property(x => x.EndDate).HasMaxLength(IndividualProfileConstants.DateMaxLength);
        builder.Property(x => x.Description).HasMaxLength(IndividualProfileConstants.ExperienceDescriptionMaxLength);

        builder.HasIndex(x => x.IndividualProfileId);
    }
}
