using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.TalentSearch;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Services.TalentSearch;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.TalentSearch;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class TalentSearchController : CareerPilotController, ITalentSearchAppService
{
    private readonly ITalentSearchAppService _talentSearchAppService;

    public TalentSearchController(ITalentSearchAppService talentSearchAppService)
    {
        _talentSearchAppService = talentSearchAppService;
    }

    /// <summary>Structured and/or free-text search with evidence and uncertainty per candidate.</summary>
    [HttpPost("talent-search")]
    [Authorize(CandidatePermissions.Search)]
    public async Task<TalentSearchResultDto> SearchAsync(TalentSearchDto input, CancellationToken cancellationToken = default)
        => await _talentSearchAppService.SearchAsync(input, cancellationToken);

    /// <summary>Candidates compared with a company position's requirements.</summary>
    [HttpGet("jobs/company/{jobId:guid}/candidates")]
    [Authorize(CandidatePermissions.Search)]
    public async Task<TalentSearchResultDto> SearchForJobAsync(
        Guid jobId,
        [FromQuery] TalentJobSearchDto input,
        CancellationToken cancellationToken = default)
        => await _talentSearchAppService.SearchForJobAsync(jobId, input, cancellationToken);
}
