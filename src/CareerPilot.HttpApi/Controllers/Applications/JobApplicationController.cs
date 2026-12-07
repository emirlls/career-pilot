using CareerPilot.Dtos.Applications;
using CareerPilot.HttpApi;
using CareerPilot.Permissions;
using CareerPilot.Services.Applications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Applications;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix + "/applications")]
public sealed class JobApplicationController : CareerPilotController
{
    private readonly IJobApplicationAppService jobApplicationAppService;

    public JobApplicationController(IJobApplicationAppService jobApplicationAppService) =>
        this.jobApplicationAppService = jobApplicationAppService;

    [HttpGet("mine")]
    [Authorize(CareerPilotPermissions.Applications.Read)]
    public Task<List<JobApplicationDto>> GetMineAsync([FromQuery] int skipCount = 0,
        [FromQuery] int maxResultCount = 50, CancellationToken cancellationToken = default) =>
        jobApplicationAppService.GetMineAsync(skipCount, maxResultCount, cancellationToken);

    [HttpPost]
    [Authorize(CareerPilotPermissions.Applications.Manage)]
    public Task<JobApplicationDto> CreateAsync([FromBody] UpsertJobApplicationDto input,
        CancellationToken cancellationToken = default) =>
        jobApplicationAppService.CreateAsync(input, cancellationToken);

    [HttpPut("{applicationId:guid}")]
    [Authorize(CareerPilotPermissions.Applications.Manage)]
    public Task<JobApplicationDto> UpdateAsync(Guid applicationId, [FromBody] UpsertJobApplicationDto input,
        CancellationToken cancellationToken = default) =>
        jobApplicationAppService.UpdateAsync(applicationId, input, cancellationToken);

    [HttpPost("{applicationId:guid}/stage")]
    [Authorize(CareerPilotPermissions.Applications.Manage)]
    public Task<JobApplicationDto> ChangeStageAsync(Guid applicationId,
        [FromBody] ChangeApplicationStageDto input, CancellationToken cancellationToken = default) =>
        jobApplicationAppService.ChangeStageAsync(applicationId, input, cancellationToken);
}
