using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.AiTasks;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.AiTasks;

public interface IAiTaskRepository : IRepository<AiTask, Guid>
{
    Task<AiTask?> FindOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    Task<List<AiTask>> GetOwnedListAsync(Guid userId, int skipCount, int maxResultCount, CancellationToken cancellationToken = default);

    Task<long> GetOwnedCountAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Tasks of the user still waiting for or running on the model.</summary>
    Task<int> GetOwnedUnfinishedCountAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns the oldest task that is due (pending and past its next attempt time) or stuck in processing.</summary>
    Task<AiTask?> FindNextDueAsync(DateTime now, DateTime staleBefore, CancellationToken cancellationToken = default);

    /// <summary>Every task of the user; the caller decides which data filters apply.</summary>
    Task<List<AiTask>> GetAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default);
}
