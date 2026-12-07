using CareerPilot.Dtos.Companies;
using CareerPilot.Repositories.Companies;
using CareerPilot.Services.Companies;
using Volo.Abp.Users;

namespace CareerPilot.Services.Companies;

public class CompanyMembershipAppService : CareerPilotAppService, ICompanyMembershipAppService
{
    private readonly ICompanyMembershipRepository companyMembershipRepository;

    public CompanyMembershipAppService(
        ICompanyMembershipRepository companyMembershipRepository)
    {
        this.companyMembershipRepository = companyMembershipRepository;
    }

    public async Task<IReadOnlyList<CompanyMembershipDto>> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var memberships = await companyMembershipRepository.GetActiveListByUserIdAsync(CurrentUser.GetId(), cancellationToken);
        return memberships
            .Select(membership => new CompanyMembershipDto(
                membership.TenantId!.Value, membership.Role, membership.JoinedAt))
            .ToArray();
    }
}
