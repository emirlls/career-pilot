using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Platform;
using CareerPilot.Permissions.Platform;
using CareerPilot.Services.Platform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace CareerPilot.Controllers.Platform;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class PlatformJobController : CareerPilotController, IPlatformJobAppService
{
    private readonly IPlatformJobAppService _platformJobAppService;

    public PlatformJobController(IPlatformJobAppService platformJobAppService)
    {
        _platformJobAppService = platformJobAppService;
    }

    /// <summary>Company and personal jobs, newest first.</summary>
    [HttpGet("platform/jobs")]
    [Authorize(PlatformPermissions.Default)]
    public async Task<PagedResultDto<PlatformJobDto>> GetListAsync(
        [FromQuery] PlatformJobListInput input,
        CancellationToken cancellationToken = default)
        => await _platformJobAppService.GetListAsync(input, cancellationToken);

    /// <summary>Closes a published company job.</summary>
    [HttpPost("platform/jobs/{id:guid}/close")]
    [Authorize(PlatformPermissions.Manage)]
    public async Task<PlatformJobDto> CloseAsync(Guid id, CancellationToken cancellationToken = default)
        => await _platformJobAppService.CloseAsync(id, cancellationToken);

    /// <summary>Deletes the job with its matches and pipeline entries.</summary>
    [HttpDelete("platform/jobs/{id:guid}")]
    [Authorize(PlatformPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await _platformJobAppService.DeleteAsync(id, cancellationToken);
}
