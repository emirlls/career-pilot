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
public class CandidateFitScoreController : CareerPilotController, ICandidateFitScoreAppService
{
    private readonly ICandidateFitScoreAppService _candidateFitScoreAppService;

    public CandidateFitScoreController(ICandidateFitScoreAppService candidateFitScoreAppService)
    {
        _candidateFitScoreAppService = candidateFitScoreAppService;
    }

    /// <summary>The stored fit scores of a posting's pipeline.</summary>
    [HttpGet("jobs/company/{jobId:guid}/fit-scores")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<List<CandidateFitScoreDto>> GetListAsync(Guid jobId, CancellationToken cancellationToken = default)
        => await _candidateFitScoreAppService.GetListAsync(jobId, cancellationToken);

    /// <summary>Scores the pipeline's candidates without a current score and returns all stored scores.</summary>
    [HttpPost("jobs/company/{jobId:guid}/fit-scores")]
    [Authorize(CandidatePermissions.Search)]
    public async Task<List<CandidateFitScoreDto>> ScoreAsync(Guid jobId, CancellationToken cancellationToken = default)
        => await _candidateFitScoreAppService.ScoreAsync(jobId, cancellationToken);
}
