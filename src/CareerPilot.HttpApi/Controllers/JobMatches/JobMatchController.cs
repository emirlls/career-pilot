using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Permissions.JobMatches;
using CareerPilot.Services.JobMatches;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace CareerPilot.Controllers.JobMatches;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class JobMatchController : CareerPilotController, IJobMatchAppService
{
    private readonly IJobMatchAppService _jobMatchAppService;

    public JobMatchController(IJobMatchAppService jobMatchAppService)
    {
        _jobMatchAppService = jobMatchAppService;
    }

    /// <summary>Queues a match of a resume (default resume when none is given) against a saved job; poll the result.</summary>
    [HttpPost("jobs/personal/{jobId:guid}/matches")]
    [Authorize(JobMatchPermissions.Create)]
    public async Task<JobMatchDto> CreatePersonalAsync(Guid jobId, JobMatchCreateDto input, CancellationToken cancellationToken = default)
        => await _jobMatchAppService.CreatePersonalAsync(jobId, input, cancellationToken);

    /// <summary>Queues a match against a published job, or returns the earlier one for the same resume and requirements.</summary>
    [HttpPost("jobs/published/{jobId:guid}/matches")]
    [Authorize(JobMatchPermissions.Create)]
    public async Task<JobMatchDto> CreatePublishedAsync(Guid jobId, JobMatchCreateDto input, CancellationToken cancellationToken = default)
        => await _jobMatchAppService.CreatePublishedAsync(jobId, input, cancellationToken);

    [HttpGet("job-matches/{id:guid}")]
    [Authorize(JobMatchPermissions.Default)]
    public async Task<JobMatchDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _jobMatchAppService.GetAsync(id, cancellationToken);

    [HttpGet("job-matches")]
    [Authorize(JobMatchPermissions.Default)]
    public async Task<PagedResultDto<JobMatchDto>> GetListAsync([FromQuery] JobMatchListInput input, CancellationToken cancellationToken = default)
        => await _jobMatchAppService.GetListAsync(input, cancellationToken);

    [HttpDelete("job-matches/{id:guid}")]
    [Authorize(JobMatchPermissions.Default)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await _jobMatchAppService.DeleteAsync(id, cancellationToken);
}
