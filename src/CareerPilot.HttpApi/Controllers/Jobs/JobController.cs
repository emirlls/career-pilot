using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Permissions.Jobs;
using CareerPilot.Services.Jobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace CareerPilot.Controllers.Jobs;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class JobController : CareerPilotController, IJobAppService
{
    private readonly IJobAppService _jobAppService;

    public JobController(IJobAppService jobAppService)
    {
        _jobAppService = jobAppService;
    }

    /// <summary>Job postings the current user saved for themself.</summary>
    [HttpGet("jobs/personal")]
    [Authorize(JobPermissions.Default)]
    public async Task<PagedResultDto<JobDto>> GetPersonalListAsync([FromQuery] JobListInput input, CancellationToken cancellationToken = default)
        => await _jobAppService.GetPersonalListAsync(input, cancellationToken);

    [HttpGet("jobs/personal/{id:guid}")]
    [Authorize(JobPermissions.Default)]
    public async Task<JobDto> GetPersonalAsync(Guid id, CancellationToken cancellationToken = default)
        => await _jobAppService.GetPersonalAsync(id, cancellationToken);

    [HttpPost("jobs/personal")]
    [Authorize(JobPermissions.ManagePersonal)]
    public async Task<JobDto> CreatePersonalAsync(JobSaveDto input, CancellationToken cancellationToken = default)
        => await _jobAppService.CreatePersonalAsync(input, cancellationToken);

    [HttpPut("jobs/personal/{id:guid}")]
    [Authorize(JobPermissions.ManagePersonal)]
    public async Task<JobDto> UpdatePersonalAsync(Guid id, JobSaveDto input, CancellationToken cancellationToken = default)
        => await _jobAppService.UpdatePersonalAsync(id, input, cancellationToken);

    [HttpDelete("jobs/personal/{id:guid}")]
    [Authorize(JobPermissions.ManagePersonal)]
    public async Task DeletePersonalAsync(Guid id, CancellationToken cancellationToken = default)
        => await _jobAppService.DeletePersonalAsync(id, cancellationToken);

    /// <summary>Open postings of every company, for anyone looking for a job.</summary>
    [HttpGet("jobs/published")]
    [Authorize(JobPermissions.Default)]
    public async Task<PagedResultDto<JobDto>> GetPublishedListAsync([FromQuery] JobListInput input, CancellationToken cancellationToken = default)
        => await _jobAppService.GetPublishedListAsync(input, cancellationToken);

    [HttpGet("jobs/published/{id:guid}")]
    [Authorize(JobPermissions.Default)]
    public async Task<JobDto> GetPublishedAsync(Guid id, CancellationToken cancellationToken = default)
        => await _jobAppService.GetPublishedAsync(id, cancellationToken);

    /// <summary>Job postings of the current company (tenant).</summary>
    [HttpGet("jobs/company")]
    [Authorize(JobPermissions.Default)]
    public async Task<PagedResultDto<JobDto>> GetCompanyListAsync([FromQuery] JobListInput input, CancellationToken cancellationToken = default)
        => await _jobAppService.GetCompanyListAsync(input, cancellationToken);

    [HttpGet("jobs/company/{id:guid}")]
    [Authorize(JobPermissions.Default)]
    public async Task<JobDto> GetCompanyAsync(Guid id, CancellationToken cancellationToken = default)
        => await _jobAppService.GetCompanyAsync(id, cancellationToken);

    /// <summary>Creates a draft posting in the current company.</summary>
    [HttpPost("jobs/company")]
    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> CreateCompanyAsync(JobSaveDto input, CancellationToken cancellationToken = default)
        => await _jobAppService.CreateCompanyAsync(input, cancellationToken);

    /// <summary>Creates a draft posting in the current company from one of the user's own saved jobs.</summary>
    [HttpPost("jobs/company/from-personal/{personalJobId:guid}")]
    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> CopyPersonalToCompanyAsync(Guid personalJobId, CancellationToken cancellationToken = default)
        => await _jobAppService.CopyPersonalToCompanyAsync(personalJobId, cancellationToken);

    [HttpPut("jobs/company/{id:guid}")]
    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> UpdateCompanyAsync(Guid id, JobSaveDto input, CancellationToken cancellationToken = default)
        => await _jobAppService.UpdateCompanyAsync(id, input, cancellationToken);

    [HttpPost("jobs/company/{id:guid}/publish")]
    [Authorize(JobPermissions.PublishCompany)]
    public async Task<JobDto> PublishCompanyAsync(Guid id, CancellationToken cancellationToken = default)
        => await _jobAppService.PublishCompanyAsync(id, cancellationToken);

    [HttpPost("jobs/company/{id:guid}/close")]
    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> CloseCompanyAsync(Guid id, CancellationToken cancellationToken = default)
        => await _jobAppService.CloseCompanyAsync(id, cancellationToken);
}
