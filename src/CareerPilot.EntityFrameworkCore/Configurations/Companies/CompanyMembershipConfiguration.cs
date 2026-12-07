using CareerPilot.Entities.Companies;
using CareerPilot.Constants;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Companies;

public sealed class CompanyMembershipConfiguration : IEntityTypeConfiguration<CompanyMembership>
{
    public void Configure(EntityTypeBuilder<CompanyMembership> builder)
    {
        builder.ToTable(DatabaseConstants.Tables.CompanyMemberships, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();
        builder.Property(membership => membership.TenantId).IsRequired();
        builder.Property(membership => membership.Role).HasConversion<string>().HasMaxLength(40).IsRequired();
        builder.Property(membership => membership.JoinedAt).IsRequired();
        builder.HasIndex(membership => new { membership.TenantId, membership.UserId }).IsUnique();
        builder.HasIndex(membership => new { membership.UserId, membership.IsActive });
    }
}
