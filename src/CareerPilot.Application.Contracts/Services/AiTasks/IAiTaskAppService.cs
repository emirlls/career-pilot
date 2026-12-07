using CareerPilot.Dtos.AiTasks;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.AiTasks;

public interface IAiTaskAppService : IApplicationService
{
    Task<AiTaskDto> SubmitChatAsync(
        CreateAiChatTaskDto input,
        CancellationToken cancellationToken = default);

    Task<AiTaskDto> GetAsync(Guid id, CancellationToken cancellationToken = default);
}
