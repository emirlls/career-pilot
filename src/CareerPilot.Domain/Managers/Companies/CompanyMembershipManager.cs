using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums;
using CareerPilot.Repositories.Companies;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.Companies;

/// <summary>Membership rules of the current company tenant. Call inside the tenant's scope.</summary>
public class CompanyMembershipManager : DomainService
{
    private readonly ICompanyMembershipRepository _companyMembershipRepository;
    private readonly ICompanyInvitationRepository _companyInvitationRepository;

    public CompanyMembershipManager(
        ICompanyMembershipRepository companyMembershipRepository,
        ICompanyInvitationRepository companyInvitationRepository
    )
    {
        _companyMembershipRepository = companyMembershipRepository;
        _companyInvitationRepository = companyInvitationRepository;
    }

    /// <summary>Accepts the invitation and creates or reactivates the user's membership with the invited role.</summary>
    public async Task<CompanyMembership> JoinAsync(
        CompanyInvitation invitation,
        Guid userId,
        string verifiedEmail,
        CancellationToken cancellationToken = default
    )
    {
        var tenantId = invitation.TenantId ?? throw new BusinessException(ExceptionCodes.CompanyInvitation.TenantRequired);
        var now = Clock.Now;
        invitation.Accept(userId, verifiedEmail, now);

        var membership = await _companyMembershipRepository.FindByUserIdAsync(userId, cancellationToken);
        if (membership is null)
        {
            membership = new CompanyMembership(GuidGenerator.Create(), tenantId, userId, invitation.Role, now);
            await _companyMembershipRepository.InsertAsync(membership, cancellationToken: cancellationToken);
        }
        else
        {
            membership.Reactivate(invitation.Role);
            await _companyMembershipRepository.UpdateAsync(membership, cancellationToken: cancellationToken);
        }

        await _companyInvitationRepository.UpdateAsync(invitation, autoSave: true, cancellationToken);
        return membership;
    }

    public async Task EnsureOwnerAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var membership = await _companyMembershipRepository.FindByUserIdAsync(userId, cancellationToken);
        if (membership is not { IsActive: true, Role: CompanyRole.Owner })
        {
            throw new BusinessException(ExceptionCodes.CompanyMembership.OwnerRequired);
        }
    }
}
