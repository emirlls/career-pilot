using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Enums;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.AiTasks;

public class EfCoreAiTaskRepository : EfCoreRepository<ICareerPilotDbContext, AiTask, Guid>, IAiTaskRepository
{
    public EfCoreAiTaskRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<AiTask?> FindOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<AiTask>> GetOwnedListAsync(
        Guid userId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetOwnedCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).LongCountAsync(t => t.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<int> GetOwnedUnfinishedCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).CountAsync(
            t => t.UserId == userId && (t.Status == AiTaskStatus.Pending || t.Status == AiTaskStatus.Processing),
            GetCancellationToken(cancellationToken));
    }

    public async Task<AiTask?> FindNextDueAsync(DateTime now, DateTime staleBefore, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(t => (t.Status == AiTaskStatus.Pending && t.NextAttemptAt <= now)
                        || (t.Status == AiTaskStatus.Processing && t.StartedAt <= staleBefore))
            .OrderBy(t => t.NextAttemptAt)
            .ThenBy(t => t.CreationTime)
            .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<AiTask>> GetAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(t => t.UserId == userId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
