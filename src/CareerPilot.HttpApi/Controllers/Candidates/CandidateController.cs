using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Services.Candidates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace CareerPilot.Controllers.Candidates;

/// <summary>The current company's candidate pool (send the company tenant); an active membership is required.</summary>
[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class CandidateController : CareerPilotController, ICandidateAppService
{
    private readonly ICandidateAppService _candidateAppService;

    public CandidateController(ICandidateAppService candidateAppService)
    {
        _candidateAppService = candidateAppService;
    }

    [HttpPost("candidates")]
    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateDto> CreateAsync(CandidateSaveDto input, CancellationToken cancellationToken = default)
        => await _candidateAppService.CreateAsync(input, cancellationToken);

    [HttpPut("candidates/{id:guid}")]
    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateDto> UpdateAsync(Guid id, CandidateSaveDto input, CancellationToken cancellationToken = default)
        => await _candidateAppService.UpdateAsync(id, input, cancellationToken);

    [HttpGet("candidates/{id:guid}")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<CandidateDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _candidateAppService.GetAsync(id, cancellationToken);

    /// <summary>Recently changed first; optionally containing a text, with a tag or in a status.</summary>
    [HttpGet("candidates")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<PagedResultDto<CandidateDto>> GetListAsync(
        [FromQuery] CandidateListInput input,
        CancellationToken cancellationToken = default)
        => await _candidateAppService.GetListAsync(input, cancellationToken);

    [HttpPost("candidates/{id:guid}/archive")]
    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateDto> ArchiveAsync(Guid id, CancellationToken cancellationToken = default)
        => await _candidateAppService.ArchiveAsync(id, cancellationToken);

    [HttpPost("candidates/{id:guid}/restore")]
    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateDto> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
        => await _candidateAppService.RestoreAsync(id, cancellationToken);

    /// <summary>Erases the candidate and all of their data for good; only the content-free audit trail stays.</summary>
    [HttpDelete("candidates/{id:guid}")]
    [Authorize(CandidatePermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await _candidateAppService.DeleteAsync(id, cancellationToken);

    /// <summary>Who did what to the candidate and when, newest first.</summary>
    [HttpGet("candidates/{id:guid}/audit")]
    [Authorize(CandidatePermissions.ViewAudit)]
    public async Task<PagedResultDto<TalentAuditEntryDto>> GetAuditListAsync(
        Guid id,
        [FromQuery] TalentAuditListInput input,
        CancellationToken cancellationToken = default)
        => await _candidateAppService.GetAuditListAsync(id, input, cancellationToken);
}
