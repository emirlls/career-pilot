using CareerPilot.Dtos.Companies;
using CareerPilot.Repositories.Companies;
using CareerPilot.Services.Companies;
using Volo.Abp.Users;

namespace CareerPilot.Services.Companies;

public sealed class CompanyMembershipAppService : CareerPilotAppService, ICompanyMembershipAppService
{
    private readonly ICompanyMembershipRepository _memberships;

    public CompanyMembershipAppService(
        ICompanyMembershipRepository memberships)
    {
        _memberships = memberships;
    }

    public async Task<IReadOnlyList<CompanyMembershipDto>> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var memberships = await _memberships.GetActiveListByUserIdAsync(CurrentUser.GetId(), cancellationToken);
        return memberships
            .Select(membership => new CompanyMembershipDto(
                membership.TenantId!.Value, membership.Role, membership.JoinedAt))
            .ToArray();
    }
}
