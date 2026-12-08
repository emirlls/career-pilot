using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Platform;
using CareerPilot.Permissions.Platform;
using CareerPilot.Services.Platform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Content;

namespace CareerPilot.Controllers.Platform;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class PlatformCandidateController : CareerPilotController, IPlatformCandidateAppService
{
    private readonly IPlatformCandidateAppService _platformCandidateAppService;

    public PlatformCandidateController(IPlatformCandidateAppService platformCandidateAppService)
    {
        _platformCandidateAppService = platformCandidateAppService;
    }

    /// <summary>Candidates of every company, newest first.</summary>
    [HttpGet("platform/candidates")]
    [Authorize(PlatformPermissions.Default)]
    public async Task<PagedResultDto<PlatformCandidateDto>> GetListAsync(
        [FromQuery] PlatformCandidateListInput input,
        CancellationToken cancellationToken = default)
        => await _platformCandidateAppService.GetListAsync(input, cancellationToken);

    /// <summary>The candidate's resume versions, newest first.</summary>
    [HttpGet("platform/candidates/{id:guid}/resumes")]
    [Authorize(PlatformPermissions.Default)]
    public async Task<List<PlatformCandidateResumeDto>> GetResumesAsync(Guid id, CancellationToken cancellationToken = default)
        => await _platformCandidateAppService.GetResumesAsync(id, cancellationToken);

    /// <summary>Downloads one of the candidate's resume files.</summary>
    [HttpGet("platform/candidates/{id:guid}/resumes/{resumeId:guid}/file")]
    [Authorize(PlatformPermissions.Default)]
    public async Task<IRemoteStreamContent> GetResumeFileAsync(Guid id, Guid resumeId, CancellationToken cancellationToken = default)
        => await _platformCandidateAppService.GetResumeFileAsync(id, resumeId, cancellationToken);

    /// <summary>Erases the candidate with their files, notes, evaluations and pipeline entries.</summary>
    [HttpDelete("platform/candidates/{id:guid}")]
    [Authorize(PlatformPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await _platformCandidateAppService.DeleteAsync(id, cancellationToken);
}
