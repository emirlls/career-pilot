using CareerPilot.Dtos.Jobs;
using CareerPilot.HttpApi;
using CareerPilot.Permissions;
using CareerPilot.Services.Jobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Jobs;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix + "/jobs")]
public sealed class JobController : CareerPilotController
{
    private readonly IJobAppService jobAppService;

    public JobController(IJobAppService jobAppService) => this.jobAppService = jobAppService;

    [HttpGet("mine")]
    [Authorize(CareerPilotPermissions.Jobs.Read)]
    public Task<List<JobDto>> GetMineAsync([FromQuery] int skipCount = 0, [FromQuery] int maxResultCount = 50,
        CancellationToken cancellationToken = default) =>
        jobAppService.GetMineAsync(skipCount, maxResultCount, cancellationToken);

    [HttpPost("mine")]
    [Authorize(CareerPilotPermissions.Jobs.ManagePersonal)]
    public Task<JobDto> CreateMineAsync([FromBody] UpsertJobDto input, CancellationToken cancellationToken = default) =>
        jobAppService.CreateMineAsync(input, cancellationToken);

    [HttpPut("mine/{jobId:guid}")]
    [Authorize(CareerPilotPermissions.Jobs.ManagePersonal)]
    public Task<JobDto> UpdateMineAsync(Guid jobId, [FromBody] UpsertJobDto input, CancellationToken cancellationToken = default) =>
        jobAppService.UpdateMineAsync(jobId, input, cancellationToken);

    [HttpDelete("mine/{jobId:guid}")]
    [Authorize(CareerPilotPermissions.Jobs.ManagePersonal)]
    public Task DeleteMineAsync(Guid jobId, CancellationToken cancellationToken = default) =>
        jobAppService.DeleteMineAsync(jobId, cancellationToken);

    [HttpGet("company")]
    [Authorize(CareerPilotPermissions.Jobs.Read)]
    public Task<List<JobDto>> GetCompanyJobsAsync([FromQuery] int skipCount = 0, [FromQuery] int maxResultCount = 50,
        CancellationToken cancellationToken = default) =>
        jobAppService.GetCompanyJobsAsync(skipCount, maxResultCount, cancellationToken);

    [HttpPost("company")]
    [Authorize(CareerPilotPermissions.Jobs.ManageCompany)]
    public Task<JobDto> CreateCompanyJobAsync([FromBody] UpsertJobDto input, CancellationToken cancellationToken = default) =>
        jobAppService.CreateCompanyJobAsync(input, cancellationToken);

    [HttpPut("company/{jobId:guid}")]
    [Authorize(CareerPilotPermissions.Jobs.ManageCompany)]
    public Task<JobDto> UpdateCompanyJobAsync(Guid jobId, [FromBody] UpsertJobDto input, CancellationToken cancellationToken = default) =>
        jobAppService.UpdateCompanyJobAsync(jobId, input, cancellationToken);

    [HttpPost("company/{jobId:guid}/publish")]
    [Authorize(CareerPilotPermissions.Jobs.PublishCompany)]
    public Task<JobDto> PublishCompanyJobAsync(Guid jobId, CancellationToken cancellationToken = default) =>
        jobAppService.PublishCompanyJobAsync(jobId, cancellationToken);

    [HttpPost("company/{jobId:guid}/close")]
    [Authorize(CareerPilotPermissions.Jobs.ManageCompany)]
    public Task<JobDto> CloseCompanyJobAsync(Guid jobId, CancellationToken cancellationToken = default) =>
        jobAppService.CloseCompanyJobAsync(jobId, cancellationToken);
}
