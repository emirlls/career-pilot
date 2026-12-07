using CareerPilot.Entities.Companies;
using CareerPilot.Constants;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace CareerPilot.Configurations.Companies;

public sealed class CompanyInvitationConfiguration : IEntityTypeConfiguration<CompanyInvitation>
{
    public void Configure(EntityTypeBuilder<CompanyInvitation> builder)
    {
        builder.ToTable(DatabaseConstants.Tables.CompanyInvitations, CareerPilotDbProperties.DbSchema);
        builder.ConfigureByConvention();
        builder.Property(invitation => invitation.TenantId).IsRequired();
        builder.Property(invitation => invitation.Email).HasMaxLength(256).IsRequired();
        builder.Property(invitation => invitation.TokenHash).HasMaxLength(64).IsRequired();
        builder.Property(invitation => invitation.Role).HasConversion<string>().HasMaxLength(40).IsRequired();
        builder.Property(invitation => invitation.ExpiresAt).IsRequired();
        builder.HasIndex(invitation => new { invitation.TenantId, invitation.TokenHash }).IsUnique();
        builder.HasIndex(invitation => new { invitation.TenantId, invitation.Email, invitation.AcceptedAt });
    }
}
