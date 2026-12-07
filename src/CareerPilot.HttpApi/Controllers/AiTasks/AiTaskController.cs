using CareerPilot.Dtos.AiTasks;
using CareerPilot.HttpApi;
using CareerPilot.Permissions;
using CareerPilot.Services.AiTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.AiTasks;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix + "/ai-tasks")]
public sealed class AiTaskController : CareerPilotController
{
    private readonly IAiTaskAppService _aiTaskAppService;

    public AiTaskController(IAiTaskAppService aiTaskAppService)
    {
        _aiTaskAppService = aiTaskAppService;
    }

    [HttpPost("chat")]
    [Authorize(CareerPilotPermissions.AiTasks.Submit)]
    public Task<AiTaskDto> SubmitChatAsync(
        CreateAiChatTaskDto input,
        CancellationToken cancellationToken = default) =>
        _aiTaskAppService.SubmitChatAsync(input, cancellationToken);

    [HttpGet("{id:guid}")]
    [Authorize(CareerPilotPermissions.AiTasks.Read)]
    public Task<AiTaskDto> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        _aiTaskAppService.GetAsync(id, cancellationToken);
}
