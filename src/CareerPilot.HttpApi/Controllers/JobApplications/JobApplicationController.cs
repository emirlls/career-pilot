using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.JobApplications;
using CareerPilot.Permissions.JobApplications;
using CareerPilot.Services.JobApplications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace CareerPilot.Controllers.JobApplications;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class JobApplicationController : CareerPilotController, IJobApplicationAppService
{
    private readonly IJobApplicationAppService _jobApplicationAppService;

    public JobApplicationController(IJobApplicationAppService jobApplicationAppService)
    {
        _jobApplicationAppService = jobApplicationAppService;
    }

    /// <summary>The current user's application records, newest first.</summary>
    [HttpGet("job-applications")]
    [Authorize(JobApplicationPermissions.Default)]
    public async Task<PagedResultDto<JobApplicationDto>> GetListAsync(
        [FromQuery] JobApplicationListInput input,
        CancellationToken cancellationToken = default)
        => await _jobApplicationAppService.GetListAsync(input, cancellationToken);

    [HttpGet("job-applications/{id:guid}")]
    [Authorize(JobApplicationPermissions.Default)]
    public async Task<JobApplicationDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _jobApplicationAppService.GetAsync(id, cancellationToken);

    [HttpPost("job-applications")]
    [Authorize(JobApplicationPermissions.Manage)]
    public async Task<JobApplicationDto> CreateAsync(JobApplicationSaveDto input, CancellationToken cancellationToken = default)
        => await _jobApplicationAppService.CreateAsync(input, cancellationToken);

    [HttpPut("job-applications/{id:guid}")]
    [Authorize(JobApplicationPermissions.Manage)]
    public async Task<JobApplicationDto> UpdateAsync(Guid id, JobApplicationSaveDto input, CancellationToken cancellationToken = default)
        => await _jobApplicationAppService.UpdateAsync(id, input, cancellationToken);

    /// <summary>Moves the application to another stage; every change is kept in its history.</summary>
    [HttpPost("job-applications/{id:guid}/stage")]
    [Authorize(JobApplicationPermissions.Manage)]
    public async Task<JobApplicationDto> ChangeStageAsync(
        Guid id,
        JobApplicationStageChangeDto input,
        CancellationToken cancellationToken = default)
        => await _jobApplicationAppService.ChangeStageAsync(id, input, cancellationToken);

    [HttpDelete("job-applications/{id:guid}")]
    [Authorize(JobApplicationPermissions.Manage)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await _jobApplicationAppService.DeleteAsync(id, cancellationToken);

    /// <summary>Applies to a company's published posting with a copy of one of the user's approved resumes.</summary>
    [HttpPost("jobs/published/{jobId:guid}/application")]
    [Authorize(JobApplicationPermissions.Manage)]
    public async Task<JobApplicationDto> ApplyAsync(Guid jobId, JobApplyDto input, CancellationToken cancellationToken = default)
        => await _jobApplicationAppService.ApplyAsync(jobId, input, cancellationToken);

    /// <summary>The user's application to the posting; empty (204) when there is none.</summary>
    [HttpGet("jobs/published/{jobId:guid}/application")]
    [Authorize(JobApplicationPermissions.Default)]
    public async Task<JobApplicationDto?> FindByJobAsync(Guid jobId, CancellationToken cancellationToken = default)
        => await _jobApplicationAppService.FindByJobAsync(jobId, cancellationToken);
}
