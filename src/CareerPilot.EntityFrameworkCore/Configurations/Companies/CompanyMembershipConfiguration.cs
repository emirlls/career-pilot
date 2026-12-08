using CareerPilot.Constants;
using CareerPilot.Entities.Companies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Companies;

public class CompanyMembershipConfiguration : IEntityTypeConfiguration<CompanyMembership>
{
    public void Configure(EntityTypeBuilder<CompanyMembership> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.CompanyMemberships, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(m => m.TenantId).IsRequired();
        builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(CompanyMembershipConstants.RoleMaxLength).IsRequired();

        builder.HasIndex(m => new { m.TenantId, m.UserId }).IsUnique();
        builder.HasIndex(m => new { m.UserId, m.IsActive });
    }
}
