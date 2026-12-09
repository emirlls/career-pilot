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
public class PlatformCompanyController : CareerPilotController, IPlatformCompanyAppService
{
    private readonly IPlatformCompanyAppService _platformCompanyAppService;

    public PlatformCompanyController(IPlatformCompanyAppService platformCompanyAppService)
    {
        _platformCompanyAppService = platformCompanyAppService;
    }

    /// <summary>Every company with its active members, jobs and candidates, newest first.</summary>
    [HttpGet("platform/companies")]
    [Authorize(PlatformPermissions.Default)]
    public async Task<PagedResultDto<PlatformCompanyDto>> GetListAsync(
        [FromQuery] PlatformCompanyListInput input,
        CancellationToken cancellationToken = default)
        => await _platformCompanyAppService.GetListAsync(input, cancellationToken);

    /// <summary>The company with all its members and its latest jobs.</summary>
    [HttpGet("platform/companies/{id:guid}")]
    [Authorize(PlatformPermissions.Default)]
    public async Task<PlatformCompanyDetailDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _platformCompanyAppService.GetAsync(id, cancellationToken);

    /// <summary>Creates the company and returns the first owner's invitation (its token only this once).</summary>
    [HttpPost("platform/companies")]
    [Authorize(PlatformPermissions.Manage)]
    public async Task<PlatformCompanyCreatedDto> CreateAsync(PlatformCompanyCreateDto input, CancellationToken cancellationToken = default)
        => await _platformCompanyAppService.CreateAsync(input, cancellationToken);

    /// <summary>Soft deletes the company; its members lose access at once.</summary>
    [HttpDelete("platform/companies/{id:guid}")]
    [Authorize(PlatformPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await _platformCompanyAppService.DeleteAsync(id, cancellationToken);

    /// <summary>Removes the company's logo.</summary>
    [HttpDelete("platform/companies/{id:guid}/photo")]
    [Authorize(PlatformPermissions.Manage)]
    public async Task RemovePhotoAsync(Guid id, CancellationToken cancellationToken = default)
        => await _platformCompanyAppService.RemovePhotoAsync(id, cancellationToken);
}
