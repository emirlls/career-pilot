using CareerPilot.Constants;
using CareerPilot.Entities.Consents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Consents;

public class UserConsentConfiguration : IEntityTypeConfiguration<UserConsent>
{
    public void Configure(EntityTypeBuilder<UserConsent> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.UserConsents, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(c => c.Type).HasConversion<string>().HasMaxLength(ConsentConstants.TypeMaxLength).IsRequired();
        builder.Property(c => c.Version).HasMaxLength(ConsentConstants.VersionMaxLength).IsRequired();

        builder.HasIndex(c => new { c.UserId, c.Type }).IsUnique();
    }
}
