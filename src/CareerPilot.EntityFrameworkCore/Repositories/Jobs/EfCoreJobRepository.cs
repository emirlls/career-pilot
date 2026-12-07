using CareerPilot.Entities.Jobs;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Repositories.Jobs;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Repositories.Jobs;

public sealed class EfCoreJobRepository : EfCoreRepository<ICareerPilotDbContext, Job, Guid>, IJobRepository
{
    private readonly IDataFilter<IMultiTenant> multiTenantDataFilter;

    public EfCoreJobRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider,
        IDataFilter<IMultiTenant> multiTenantDataFilter) : base(dbContextProvider)
    {
        this.multiTenantDataFilter = multiTenantDataFilter;
    }

    public async Task<List<Job>> GetPersonalJobsAsync(Guid ownerUserId, int skipCount, int maxResultCount,
        CancellationToken cancellationToken = default)
    {
        using (multiTenantDataFilter.Disable())
        {
            return await (await GetQueryableAsync())
                .Where(job => job.TenantId == null && job.OwnerUserId == ownerUserId)
                .OrderByDescending(job => job.CreationTime)
                .Skip(skipCount).Take(maxResultCount)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<Job?> FindPersonalJobAsync(Guid jobId, Guid ownerUserId, CancellationToken cancellationToken = default)
    {
        using (multiTenantDataFilter.Disable())
        {
            return await (await GetQueryableAsync()).FirstOrDefaultAsync(
                job => job.Id == jobId && job.TenantId == null && job.OwnerUserId == ownerUserId,
                GetCancellationToken(cancellationToken));
        }
    }

    public async Task<List<Job>> GetCompanyJobsAsync(Guid tenantId, int skipCount, int maxResultCount,
        CancellationToken cancellationToken = default) =>
        await (await GetQueryableAsync())
            .Where(job => job.TenantId == tenantId)
            .OrderByDescending(job => job.CreationTime)
            .Skip(skipCount).Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));

    public async Task<Job?> FindCompanyJobAsync(Guid jobId, Guid tenantId, CancellationToken cancellationToken = default) =>
        await (await GetQueryableAsync()).FirstOrDefaultAsync(
            job => job.Id == jobId && job.TenantId == tenantId,
            GetCancellationToken(cancellationToken));
}
