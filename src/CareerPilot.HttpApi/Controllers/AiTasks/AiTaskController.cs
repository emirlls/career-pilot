using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Permissions.AiTasks;
using CareerPilot.Services.AiTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace CareerPilot.Controllers.AiTasks;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class AiTaskController : CareerPilotController, IAiTaskAppService
{
    private readonly IAiTaskAppService _iAiTaskAppService;

    public AiTaskController(IAiTaskAppService aiTaskAppService)
    {
        _iAiTaskAppService = aiTaskAppService;
    }

    /// <summary>Queues a chat request for the local model. The answer arrives asynchronously; poll the task.</summary>
    [HttpPost("ai-tasks/chat")]
    [Authorize(AiTaskPermissions.Submit)]
    public async Task<AiTaskDto> CreateChatAsync(AiChatTaskCreateDto input, CancellationToken cancellationToken = default)
        => await _iAiTaskAppService.CreateChatAsync(input, cancellationToken);

    /// <summary>One of the current user's AI tasks with its status and, once completed, the answer.</summary>
    [HttpGet("ai-tasks/{id:guid}")]
    [Authorize(AiTaskPermissions.Default)]
    public async Task<AiTaskDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iAiTaskAppService.GetAsync(id, cancellationToken);

    /// <summary>The current user's AI tasks, newest first.</summary>
    [HttpGet("ai-tasks")]
    [Authorize(AiTaskPermissions.Default)]
    public async Task<PagedResultDto<AiTaskDto>> GetListAsync([FromQuery] AiTaskListInput input, CancellationToken cancellationToken = default)
        => await _iAiTaskAppService.GetListAsync(input, cancellationToken);
}
