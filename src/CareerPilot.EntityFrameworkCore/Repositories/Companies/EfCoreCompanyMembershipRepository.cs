using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Companies;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Enums;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Repositories.Companies;

public class EfCoreCompanyMembershipRepository
    : EfCoreRepository<ICareerPilotDbContext, CompanyMembership, Guid>, ICompanyMembershipRepository
{
    public EfCoreCompanyMembershipRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<CompanyMembership?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(m => m.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<CompanyMembership>> GetActiveListByUserIdAcrossTenantsAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetQueryableAsync())
                .Where(m => m.UserId == userId && m.IsActive)
                .OrderBy(m => m.JoinedAt)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<int> GetActiveOwnerCountAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetQueryableAsync())
                .CountAsync(m => m.TenantId == tenantId && m.IsActive && m.Role == CompanyRole.Owner, GetCancellationToken(cancellationToken));
        }
    }

    public async Task<List<CompanyMembership>> GetListByTenantAcrossTenantsAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default
    )
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetQueryableAsync())
                .Where(m => m.TenantId == tenantId)
                .OrderBy(m => m.JoinedAt)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<Dictionary<Guid, int>> GetActiveCountsByTenantAcrossTenantsAsync(
        IReadOnlyCollection<Guid> tenantIds,
        CancellationToken cancellationToken = default
    )
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetQueryableAsync())
                .Where(m => m.IsActive && m.TenantId != null && tenantIds.Contains(m.TenantId.Value))
                .GroupBy(m => m.TenantId!.Value)
                .Select(g => new { TenantId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.TenantId, x => x.Count, GetCancellationToken(cancellationToken));
        }
    }
}
