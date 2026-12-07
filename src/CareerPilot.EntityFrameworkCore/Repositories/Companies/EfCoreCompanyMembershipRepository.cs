using CareerPilot.Entities.Companies;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Repositories.Companies;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Repositories.Companies;

public sealed class EfCoreCompanyMembershipRepository
    : EfCoreRepository<ICareerPilotDbContext, CompanyMembership, Guid>, ICompanyMembershipRepository
{
    private readonly IDataFilter<IMultiTenant> _multiTenantFilter;

    public EfCoreCompanyMembershipRepository(
        IDbContextProvider<ICareerPilotDbContext> dbContextProvider,
        IDataFilter<IMultiTenant> multiTenantFilter) : base(dbContextProvider)
    {
        _multiTenantFilter = multiTenantFilter;
    }

    public async Task<CompanyMembership?> FindByTenantAndUserIdAsync(
        Guid tenantId, Guid userId, CancellationToken cancellationToken = default) =>
        await (await GetQueryableAsync()).FirstOrDefaultAsync(
            membership => membership.TenantId == tenantId && membership.UserId == userId,
            GetCancellationToken(cancellationToken));

    public async Task<IReadOnlyList<CompanyMembership>> GetActiveListByUserIdAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        using (_multiTenantFilter.Disable())
        {
            return await (await GetQueryableAsync())
                .Where(membership => membership.UserId == userId && membership.IsActive)
                .OrderBy(membership => membership.TenantId)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }
}
