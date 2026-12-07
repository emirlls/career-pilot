using CareerPilot.Dtos.Companies;
using CareerPilot.HttpApi;
using CareerPilot.Services.Companies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Companies;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix + "/company-membership")]
public sealed class CompanyMembershipController : CareerPilotController
{
    private readonly ICompanyMembershipAppService _companyMembershipAppService;

    public CompanyMembershipController(ICompanyMembershipAppService companyMembershipAppService)
    {
        _companyMembershipAppService = companyMembershipAppService;
    }

    [HttpGet("mine")]
    public async Task<IReadOnlyList<CompanyMembershipDto>> GetMineAsync(CancellationToken cancellationToken = default) =>
        await _companyMembershipAppService.GetMineAsync(cancellationToken);
}
