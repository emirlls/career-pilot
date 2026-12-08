using CareerPilot.Constants;
using CareerPilot.Entities.Companies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Companies;

public class CompanyInvitationConfiguration : IEntityTypeConfiguration<CompanyInvitation>
{
    public void Configure(EntityTypeBuilder<CompanyInvitation> builder)
    {
        builder.ToTable(CareerPilotDbProperties.DbTablePrefix + DatabaseConstants.Tables.CompanyInvitations, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(i => i.TenantId).IsRequired();
        builder.Property(i => i.Email).IsRequired().HasMaxLength(CompanyInvitationConstants.EmailMaxLength);
        builder.Property(i => i.TokenHash).IsRequired().HasMaxLength(CompanyInvitationConstants.TokenHashLength);
        builder.Property(i => i.Role).HasConversion<string>().HasMaxLength(CompanyInvitationConstants.RoleMaxLength).IsRequired();

        builder.HasIndex(i => i.TokenHash).IsUnique();
        builder.HasIndex(i => new { i.TenantId, i.Email });
    }
}
