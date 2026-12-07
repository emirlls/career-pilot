using CareerPilot.Entities.AiTasks;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Repositories.AiTasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Repositories.AiTasks;

public sealed class EfCoreAiTaskRepository
    : EfCoreRepository<ICareerPilotDbContext, AiTask, Guid>, IAiTaskRepository
{
    private readonly IDataFilter<IMultiTenant> multiTenantFilter;

    public EfCoreAiTaskRepository(
        IDbContextProvider<ICareerPilotDbContext> dbContextProvider,
        IDataFilter<IMultiTenant> multiTenantFilter)
        : base(dbContextProvider)
    {
        this.multiTenantFilter = multiTenantFilter;
    }

    public async Task<AiTask?> FindOwnedAsync(
        Guid id,
        Guid userId,
        Guid? tenantId,
        CancellationToken cancellationToken = default) =>
        await (await GetQueryableAsync()).FirstOrDefaultAsync(
            task => task.Id == id && task.UserId == userId && task.TenantId == tenantId,
            GetCancellationToken(cancellationToken));

    public async Task<AiTask?> FindNextPendingOrStaleAsync(
        DateTime staleProcessingBefore,
        CancellationToken cancellationToken = default)
    {
        using (multiTenantFilter.Disable())
        {
            return await (await GetQueryableAsync())
                .Where(task => task.Status == CareerPilot.Enums.AiTasks.AiTaskStatus.Pending ||
                               (task.Status == CareerPilot.Enums.AiTasks.AiTaskStatus.Processing &&
                                task.StartedAt < staleProcessingBefore))
                .OrderBy(task => task.CreationTime)
                .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
        }
    }
}
