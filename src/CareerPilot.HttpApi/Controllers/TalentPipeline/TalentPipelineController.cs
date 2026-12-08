using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Services.TalentPipeline;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.TalentPipeline;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class TalentPipelineController : CareerPilotController, ITalentPipelineAppService
{
    private readonly ITalentPipelineAppService _talentPipelineAppService;

    public TalentPipelineController(ITalentPipelineAppService talentPipelineAppService)
    {
        _talentPipelineAppService = talentPipelineAppService;
    }

    /// <summary>Adds a candidate to a company position.</summary>
    [HttpPost("talent-pipeline")]
    [Authorize(CandidatePermissions.ManagePipeline)]
    public async Task<PipelineEntryDto> AddAsync(PipelineEntryCreateDto input, CancellationToken cancellationToken = default)
        => await _talentPipelineAppService.AddAsync(input, cancellationToken);

    [HttpGet("talent-pipeline/{id:guid}")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<PipelineEntryDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _talentPipelineAppService.GetAsync(id, cancellationToken);

    [HttpGet("jobs/company/{jobId:guid}/pipeline")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<List<PipelineEntryDto>> GetListByJobAsync(
        Guid jobId,
        [FromQuery] PipelineEntryListInput input,
        CancellationToken cancellationToken = default)
        => await _talentPipelineAppService.GetListByJobAsync(jobId, input, cancellationToken);

    [HttpGet("candidates/{candidateId:guid}/pipeline")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<List<PipelineEntryDto>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default)
        => await _talentPipelineAppService.GetListByCandidateAsync(candidateId, cancellationToken);

    /// <summary>Moves the candidate; rejection too is only ever a person's decision.</summary>
    [HttpPut("talent-pipeline/{id:guid}/stage")]
    [Authorize(CandidatePermissions.ManagePipeline)]
    public async Task<PipelineEntryDto> ChangeStageAsync(Guid id, PipelineStageUpdateDto input, CancellationToken cancellationToken = default)
        => await _talentPipelineAppService.ChangeStageAsync(id, input, cancellationToken);

    [HttpDelete("talent-pipeline/{id:guid}")]
    [Authorize(CandidatePermissions.ManagePipeline)]
    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
        => await _talentPipelineAppService.RemoveAsync(id, cancellationToken);

    /// <summary>Creates or replaces the caller's own evaluation.</summary>
    [HttpPut("talent-pipeline/{id:guid}/evaluations/mine")]
    [Authorize(CandidatePermissions.Evaluate)]
    public async Task<CandidateEvaluationDto> SaveEvaluationAsync(
        Guid id,
        CandidateEvaluationSaveDto input,
        CancellationToken cancellationToken = default)
        => await _talentPipelineAppService.SaveEvaluationAsync(id, input, cancellationToken);

    [HttpGet("talent-pipeline/{id:guid}/evaluations")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<List<CandidateEvaluationDto>> GetEvaluationsAsync(Guid id, CancellationToken cancellationToken = default)
        => await _talentPipelineAppService.GetEvaluationsAsync(id, cancellationToken);
}
