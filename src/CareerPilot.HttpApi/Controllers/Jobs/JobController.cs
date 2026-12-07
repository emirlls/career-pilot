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
    private readonly IJobAppService _iJobAppService;

    public JobController(IJobAppService jobAppService)
    {
        _iJobAppService = jobAppService;
    }

    /// <summary>Job postings the current user saved for themself.</summary>
    [HttpGet("jobs/personal")]
    [Authorize(JobPermissions.Default)]
    public async Task<PagedResultDto<JobDto>> GetPersonalListAsync([FromQuery] JobListInput input, CancellationToken cancellationToken = default)
        => await _iJobAppService.GetPersonalListAsync(input, cancellationToken);

    [HttpGet("jobs/personal/{id:guid}")]
    [Authorize(JobPermissions.Default)]
    public async Task<JobDto> GetPersonalAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iJobAppService.GetPersonalAsync(id, cancellationToken);

    [HttpPost("jobs/personal")]
    [Authorize(JobPermissions.ManagePersonal)]
    public async Task<JobDto> CreatePersonalAsync(JobSaveDto input, CancellationToken cancellationToken = default)
        => await _iJobAppService.CreatePersonalAsync(input, cancellationToken);

    [HttpPut("jobs/personal/{id:guid}")]
    [Authorize(JobPermissions.ManagePersonal)]
    public async Task<JobDto> UpdatePersonalAsync(Guid id, JobSaveDto input, CancellationToken cancellationToken = default)
        => await _iJobAppService.UpdatePersonalAsync(id, input, cancellationToken);

    [HttpDelete("jobs/personal/{id:guid}")]
    [Authorize(JobPermissions.ManagePersonal)]
    public async Task DeletePersonalAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iJobAppService.DeletePersonalAsync(id, cancellationToken);

    /// <summary>Job postings of the current company (tenant).</summary>
    [HttpGet("jobs/company")]
    [Authorize(JobPermissions.Default)]
    public async Task<PagedResultDto<JobDto>> GetCompanyListAsync([FromQuery] JobListInput input, CancellationToken cancellationToken = default)
        => await _iJobAppService.GetCompanyListAsync(input, cancellationToken);

    [HttpGet("jobs/company/{id:guid}")]
    [Authorize(JobPermissions.Default)]
    public async Task<JobDto> GetCompanyAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iJobAppService.GetCompanyAsync(id, cancellationToken);

    /// <summary>Creates a draft posting in the current company.</summary>
    [HttpPost("jobs/company")]
    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> CreateCompanyAsync(JobSaveDto input, CancellationToken cancellationToken = default)
        => await _iJobAppService.CreateCompanyAsync(input, cancellationToken);

    [HttpPut("jobs/company/{id:guid}")]
    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> UpdateCompanyAsync(Guid id, JobSaveDto input, CancellationToken cancellationToken = default)
        => await _iJobAppService.UpdateCompanyAsync(id, input, cancellationToken);

    [HttpPost("jobs/company/{id:guid}/publish")]
    [Authorize(JobPermissions.PublishCompany)]
    public async Task<JobDto> PublishCompanyAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iJobAppService.PublishCompanyAsync(id, cancellationToken);

    [HttpPost("jobs/company/{id:guid}/close")]
    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> CloseCompanyAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iJobAppService.CloseCompanyAsync(id, cancellationToken);
}
