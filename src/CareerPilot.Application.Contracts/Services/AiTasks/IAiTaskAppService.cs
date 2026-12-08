using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.AiTasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.AiTasks;

public interface IAiTaskAppService : IApplicationService
{
    /// <summary>Queues a chat request for the local model; poll <see cref="GetAsync"/> for the answer.</summary>
    Task<AiTaskDto> CreateChatAsync(AiChatTaskCreateDto input, CancellationToken cancellationToken = default);

    Task<AiTaskDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResultDto<AiTaskDto>> GetListAsync(AiTaskListInput input, CancellationToken cancellationToken = default);
}
