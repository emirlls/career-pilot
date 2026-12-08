using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Permissions.Jobs;
using CareerPilot.Services.Jobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Jobs;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class JobRequirementExtractionController : CareerPilotController, IJobRequirementExtractionAppService
{
    private readonly IJobRequirementExtractionAppService _iJobRequirementExtractionAppService;

    public JobRequirementExtractionController(IJobRequirementExtractionAppService jobRequirementExtractionAppService)
    {
        _iJobRequirementExtractionAppService = jobRequirementExtractionAppService;
    }

    /// <summary>Queues requirement extraction for a personal job; poll the returned AI task.</summary>
    [HttpPost("jobs/personal/{jobId:guid}/requirement-extraction")]
    [Authorize(JobPermissions.ManagePersonal)]
    public async Task<AiTaskDto> ExtractPersonalAsync(Guid jobId, CancellationToken cancellationToken = default)
        => await _iJobRequirementExtractionAppService.ExtractPersonalAsync(jobId, cancellationToken);

    /// <summary>Queues requirement extraction for a job of the current company; poll the returned AI task.</summary>
    [HttpPost("jobs/company/{jobId:guid}/requirement-extraction")]
    [Authorize(JobPermissions.ManageCompany)]
    public async Task<AiTaskDto> ExtractCompanyAsync(Guid jobId, CancellationToken cancellationToken = default)
        => await _iJobRequirementExtractionAppService.ExtractCompanyAsync(jobId, cancellationToken);
}
