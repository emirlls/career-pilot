using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Dashboard;
using CareerPilot.Permissions.MyAccount;
using CareerPilot.Services.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Dashboard;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class IndividualDashboardController : CareerPilotController, IIndividualDashboardAppService
{
    private readonly IIndividualDashboardAppService _iIndividualDashboardAppService;

    public IndividualDashboardController(IIndividualDashboardAppService individualDashboardAppService)
    {
        _iIndividualDashboardAppService = individualDashboardAppService;
    }

    /// <summary>The current user's overview: setup, resumes, applications, follow-ups, matches and practice.</summary>
    [HttpGet("my-dashboard")]
    [Authorize(MyAccountPermissions.Default)]
    public async Task<IndividualDashboardDto> GetMineAsync(CancellationToken cancellationToken = default)
        => await _iIndividualDashboardAppService.GetMineAsync(cancellationToken);
}
