using CareerPilot.Constants;
using CareerPilot.Entities.IndividualProfiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.IndividualProfiles;

public class ProfileEducationConfiguration : IEntityTypeConfiguration<ProfileEducation>
{
    public void Configure(EntityTypeBuilder<ProfileEducation> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.IndividualProfileEducations, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(x => x.Institution).IsRequired().HasMaxLength(IndividualProfileConstants.InstitutionMaxLength);
        builder.Property(x => x.Degree).HasMaxLength(IndividualProfileConstants.DegreeMaxLength);
        builder.Property(x => x.Field).HasMaxLength(IndividualProfileConstants.FieldMaxLength);
        builder.Property(x => x.StartDate).HasMaxLength(IndividualProfileConstants.DateMaxLength);
        builder.Property(x => x.EndDate).HasMaxLength(IndividualProfileConstants.DateMaxLength);

        builder.HasIndex(x => x.IndividualProfileId);
    }
}
