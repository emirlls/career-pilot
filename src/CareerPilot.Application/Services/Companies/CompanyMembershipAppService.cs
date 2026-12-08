using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Companies;
using CareerPilot.Permissions.CompanyMemberships;
using CareerPilot.Profiles.Companies;
using CareerPilot.Repositories.Companies;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Users;

namespace CareerPilot.Services.Companies;

[Authorize]
public class CompanyMembershipAppService : CareerPilotAppService, ICompanyMembershipAppService
{
    private readonly ICompanyMembershipRepository _iCompanyMembershipRepository;
    private readonly CompanyMapper _companyMapper;

    public CompanyMembershipAppService(ICompanyMembershipRepository companyMembershipRepository, CompanyMapper companyMapper)
    {
        _iCompanyMembershipRepository = companyMembershipRepository;
        _companyMapper = companyMapper;
    }

    [Authorize(CompanyMembershipPermissions.Default)]
    public async Task<List<CompanyMembershipDto>> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var memberships = await _iCompanyMembershipRepository.GetActiveListByUserIdAcrossTenantsAsync(CurrentUser.GetId(), cancellationToken);
        return memberships.Select(_companyMapper.ToDto).ToList();
    }
}
