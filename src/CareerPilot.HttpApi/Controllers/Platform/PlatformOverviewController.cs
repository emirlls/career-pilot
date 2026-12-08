using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Platform;
using CareerPilot.Permissions.Platform;
using CareerPilot.Services.Platform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Platform;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class PlatformOverviewController : CareerPilotController, IPlatformOverviewAppService
{
    private readonly IPlatformOverviewAppService _platformOverviewAppService;

    public PlatformOverviewController(IPlatformOverviewAppService platformOverviewAppService)
    {
        _platformOverviewAppService = platformOverviewAppService;
    }

    /// <summary>Platform-wide totals (host side only).</summary>
    [HttpGet("platform/overview")]
    [Authorize(PlatformPermissions.Default)]
    public async Task<PlatformOverviewDto> GetAsync(CancellationToken cancellationToken = default)
        => await _platformOverviewAppService.GetAsync(cancellationToken);
}
