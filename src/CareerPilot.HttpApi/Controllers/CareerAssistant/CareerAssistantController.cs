using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Dtos.CareerAssistant;
using CareerPilot.Permissions.CareerAssistant;
using CareerPilot.Services.CareerAssistant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.CareerAssistant;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class CareerAssistantController : CareerPilotController, ICareerAssistantAppService
{
    private readonly ICareerAssistantAppService _iCareerAssistantAppService;

    public CareerAssistantController(ICareerAssistantAppService careerAssistantAppService)
    {
        _iCareerAssistantAppService = careerAssistantAppService;
    }

    /// <summary>
    /// Queues a question; poll <c>ai-tasks/{id}</c>. The completed task's <c>assistantAnswer</c> carries the answer,
    /// its citations and whether it rests on the user's own sources.
    /// </summary>
    [HttpPost("career-assistant/questions")]
    [Authorize(CareerAssistantPermissions.Ask)]
    public async Task<AiTaskDto> AskAsync(CareerAssistantQuestionDto input, CancellationToken cancellationToken = default)
        => await _iCareerAssistantAppService.AskAsync(input, cancellationToken);
}
