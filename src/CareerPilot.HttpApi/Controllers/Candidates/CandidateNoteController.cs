using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Services.Candidates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Candidates;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class CandidateNoteController : CareerPilotController, ICandidateNoteAppService
{
    private readonly ICandidateNoteAppService _candidateNoteAppService;

    public CandidateNoteController(ICandidateNoteAppService candidateNoteAppService)
    {
        _candidateNoteAppService = candidateNoteAppService;
    }

    [HttpPost("candidates/{candidateId:guid}/notes")]
    [Authorize(CandidatePermissions.Note)]
    public async Task<CandidateNoteDto> CreateAsync(Guid candidateId, CandidateNoteSaveDto input, CancellationToken cancellationToken = default)
        => await _candidateNoteAppService.CreateAsync(candidateId, input, cancellationToken);

    /// <summary>Only the author can change the note.</summary>
    [HttpPut("candidates/{candidateId:guid}/notes/{id:guid}")]
    [Authorize(CandidatePermissions.Note)]
    public async Task<CandidateNoteDto> UpdateAsync(
        Guid candidateId,
        Guid id,
        CandidateNoteSaveDto input,
        CancellationToken cancellationToken = default)
        => await _candidateNoteAppService.UpdateAsync(candidateId, id, input, cancellationToken);

    /// <summary>Newest first, with author and change times.</summary>
    [HttpGet("candidates/{candidateId:guid}/notes")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<List<CandidateNoteDto>> GetListAsync(Guid candidateId, CancellationToken cancellationToken = default)
        => await _candidateNoteAppService.GetListAsync(candidateId, cancellationToken);

    /// <summary>Only the author can delete the note.</summary>
    [HttpDelete("candidates/{candidateId:guid}/notes/{id:guid}")]
    [Authorize(CandidatePermissions.Note)]
    public async Task DeleteAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
        => await _candidateNoteAppService.DeleteAsync(candidateId, id, cancellationToken);
}
