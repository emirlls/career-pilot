using CareerPilot.Entities.AiTasks;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.AiTasks;

public interface IAiTaskRepository : IRepository<AiTask, Guid>
{
    Task<AiTask?> FindOwnedAsync(
        Guid id,
        Guid userId,
        Guid? tenantId,
        CancellationToken cancellationToken = default);

    Task<AiTask?> FindNextPendingOrStaleAsync(
        DateTime staleProcessingBefore,
        CancellationToken cancellationToken = default);
}
