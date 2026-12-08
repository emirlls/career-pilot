using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Repositories.Companies;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.Companies;

/// <summary>
/// The company a request acts in. The tenant chosen by the client only selects the context: access needs an active
/// membership of that company as well as the permission, so a removed member loses access at once.
/// </summary>
public class CompanyAccessManager : DomainService
{
    private readonly ICompanyMembershipRepository _companyMembershipRepository;

    public CompanyAccessManager(ICompanyMembershipRepository companyMembershipRepository)
    {
        _companyMembershipRepository = companyMembershipRepository;
    }

    /// <returns>The current company tenant.</returns>
    public async Task<Guid> EnsureActiveMemberAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var tenantId = CurrentTenant.Id ?? throw new BusinessException(ExceptionCodes.Candidate.TenantRequired);
        var membership = await _companyMembershipRepository.FindByUserIdAsync(userId, cancellationToken);
        if (membership is not { IsActive: true } || membership.TenantId != tenantId)
        {
            throw new BusinessException(ExceptionCodes.CompanyMembership.MembershipRequired);
        }

        return tenantId;
    }
}
