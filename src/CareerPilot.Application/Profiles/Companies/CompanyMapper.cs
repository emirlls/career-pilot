using CareerPilot.Dtos.Companies;
using CareerPilot.Entities.Companies;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.Companies;

public class CompanyMapper : ITransientDependency
{
    /// <param name="token">The secret link token; pass it only right after the invitation was created.</param>
    /// <param name="emailSent">Whether the link was mailed; known only right after the invitation was created.</param>
    public CompanyInvitationDto ToDto(CompanyInvitation invitation, string? token = null, bool? emailSent = null)
    {
        return new CompanyInvitationDto(
            invitation.Id,
            invitation.TenantId!.Value,
            invitation.Email,
            invitation.Role,
            invitation.ExpiresAt,
            invitation.AcceptedAt is not null,
            invitation.IsRevoked,
            token,
            emailSent
        );
    }

    public CompanyMembershipDto ToDto(CompanyMembership membership)
    {
        return new CompanyMembershipDto(membership.TenantId!.Value, membership.Role, membership.JoinedAt);
    }
}
