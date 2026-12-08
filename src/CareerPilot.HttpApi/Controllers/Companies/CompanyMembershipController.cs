using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Companies;
using CareerPilot.Permissions.CompanyMemberships;
using CareerPilot.Services.Companies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Companies;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class CompanyMembershipController : CareerPilotController, ICompanyMembershipAppService
{
    private readonly ICompanyMembershipAppService _companyMembershipAppService;

    public CompanyMembershipController(ICompanyMembershipAppService companyMembershipAppService)
    {
        _companyMembershipAppService = companyMembershipAppService;
    }

    /// <summary>The companies the current user is an active member of.</summary>
    [HttpGet("company-memberships/mine")]
    [Authorize(CompanyMembershipPermissions.Default)]
    public async Task<List<CompanyMembershipDto>> GetMineAsync(CancellationToken cancellationToken = default)
        => await _companyMembershipAppService.GetMineAsync(cancellationToken);
}
