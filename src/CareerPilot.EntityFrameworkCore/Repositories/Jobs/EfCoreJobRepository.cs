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
using CareerPilot.Enums;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Linq;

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

    public async Task<List<Job>> GetPublishedListAcrossTenantsAsync(
        DateTime now,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    )
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetPublishedQueryableAsync(now))
                .OrderByDescending(j => j.PublishedAt)
                .ThenByDescending(j => j.CreationTime)
                .Skip(skipCount)
                .Take(maxResultCount)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<long> GetPublishedCountAcrossTenantsAsync(DateTime now, CancellationToken cancellationToken = default)
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetPublishedQueryableAsync(now)).LongCountAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<Job?> FindPublishedAcrossTenantsAsync(Guid id, DateTime now, CancellationToken cancellationToken = default)
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetPublishedQueryableAsync(now))
                .FirstOrDefaultAsync(j => j.Id == id, GetCancellationToken(cancellationToken));
        }
    }

    /// <summary>Call with the multi-tenant data filter disabled.</summary>
    private async Task<IQueryable<Job>> GetPublishedQueryableAsync(DateTime now)
    {
        return (await GetQueryableAsync())
            .Where(j => j.TenantId != null && j.Status == JobStatus.Published && (j.ClosingAt == null || j.ClosingAt > now));
    }

    public async Task<List<Job>> GetAllPersonalAsync(Guid ownerUserId, CancellationToken cancellationToken = default)
    {
        return await (await GetPersonalQueryableAsync(ownerUserId)).ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Job>> GetListAcrossTenantsAsync(
        string? filter,
        JobStatus? status,
        bool? isPersonal,
        Guid? tenantId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    )
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetFilteredAcrossTenantsQueryAsync(filter, status, isPersonal, tenantId))
                .OrderByDescending(j => j.CreationTime)
                .Skip(skipCount)
                .Take(maxResultCount)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<long> GetCountAcrossTenantsAsync(
        string? filter,
        JobStatus? status,
        bool? isPersonal,
        Guid? tenantId,
        CancellationToken cancellationToken = default
    )
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetFilteredAcrossTenantsQueryAsync(filter, status, isPersonal, tenantId))
                .LongCountAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<Dictionary<Guid, long>> GetCountsByTenantAcrossTenantsAsync(
        IReadOnlyCollection<Guid> tenantIds,
        CancellationToken cancellationToken = default
    )
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetQueryableAsync())
                .Where(j => j.TenantId != null && tenantIds.Contains(j.TenantId.Value))
                .GroupBy(j => j.TenantId!.Value)
                .Select(g => new { TenantId = g.Key, Count = g.LongCount() })
                .ToDictionaryAsync(x => x.TenantId, x => x.Count, GetCancellationToken(cancellationToken));
        }
    }

    public async Task<Job?> FindAcrossTenantsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetQueryableAsync()).FirstOrDefaultAsync(j => j.Id == id, GetCancellationToken(cancellationToken));
        }
    }

    private async Task<IQueryable<Job>> GetFilteredAcrossTenantsQueryAsync(
        string? filter,
        JobStatus? status,
        bool? isPersonal,
        Guid? tenantId
    )
    {
        var pattern = string.IsNullOrWhiteSpace(filter) ? null : $"%{filter.Trim().ToLowerInvariant()}%";
        return (await GetQueryableAsync())
            .WhereIf(status.HasValue, j => j.Status == status)
            .WhereIf(isPersonal == true, j => j.TenantId == null)
            .WhereIf(isPersonal == false, j => j.TenantId != null)
            .WhereIf(tenantId.HasValue, j => j.TenantId == tenantId)
            .WhereIf(
                pattern is not null,
                j => EF.Functions.Like(j.Title.ToLower(), pattern!) || EF.Functions.Like(j.CompanyName.ToLower(), pattern!));
    }
}
