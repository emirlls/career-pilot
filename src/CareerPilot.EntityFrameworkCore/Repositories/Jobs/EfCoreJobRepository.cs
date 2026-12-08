using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Jobs;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.Jobs;

public class EfCoreJobRepository : EfCoreRepository<ICareerPilotDbContext, Job, Guid>, IJobRepository
{
    public EfCoreJobRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<Job?> FindPersonalAsync(Guid id, Guid ownerUserId, CancellationToken cancellationToken = default)
    {
        return await (await GetPersonalQueryableAsync(ownerUserId))
            .FirstOrDefaultAsync(j => j.Id == id, GetCancellationToken(cancellationToken));
    }

    public async Task<List<Job>> GetPersonalListAsync(
        Guid ownerUserId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetPersonalQueryableAsync(ownerUserId))
            .OrderByDescending(j => j.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetPersonalCountAsync(Guid ownerUserId, CancellationToken cancellationToken = default)
    {
        return await (await GetPersonalQueryableAsync(ownerUserId)).LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<Job?> FindCompanyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await (await GetCompanyQueryableAsync())
            .FirstOrDefaultAsync(j => j.Id == id, GetCancellationToken(cancellationToken));
    }

    public async Task<List<Job>> GetCompanyListAsync(int skipCount, int maxResultCount, CancellationToken cancellationToken = default)
    {
        return await (await GetCompanyQueryableAsync())
            .OrderByDescending(j => j.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCompanyCountAsync(CancellationToken cancellationToken = default)
    {
        return await (await GetCompanyQueryableAsync()).LongCountAsync(GetCancellationToken(cancellationToken));
    }

    private async Task<IQueryable<Job>> GetPersonalQueryableAsync(Guid ownerUserId)
    {
        return (await GetQueryableAsync()).Where(j => j.TenantId == null && j.OwnerUserId == ownerUserId);
    }

    /// <summary>The multi-tenant data filter limits the query to the current company.</summary>
    private async Task<IQueryable<Job>> GetCompanyQueryableAsync()
    {
        return (await GetQueryableAsync()).Where(j => j.TenantId != null);
    }

    public async Task<List<Job>> GetAllPersonalAsync(Guid ownerUserId, CancellationToken cancellationToken = default)
    {
        return await (await GetPersonalQueryableAsync(ownerUserId)).ToListAsync(GetCancellationToken(cancellationToken));
    }
}
