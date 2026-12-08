using CareerPilot.Constants;
using CareerPilot.Entities.IndividualProfiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.IndividualProfiles;

public class ProfileCertificationConfiguration : IEntityTypeConfiguration<ProfileCertification>
{
    public void Configure(EntityTypeBuilder<ProfileCertification> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.IndividualProfileCertifications, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(x => x.Name).IsRequired().HasMaxLength(IndividualProfileConstants.CertificationNameMaxLength);
        builder.Property(x => x.Issuer).HasMaxLength(IndividualProfileConstants.CertificationIssuerMaxLength);
        builder.Property(x => x.IssueDate).HasMaxLength(IndividualProfileConstants.DateMaxLength);

        builder.HasIndex(x => x.IndividualProfileId);
    }
}
