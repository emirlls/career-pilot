using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Companies;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Companies;

public interface ICompanyMembershipRepository : IRepository<CompanyMembership, Guid>
{
    Task<CompanyMembership?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Lists the active memberships of a user in every tenant.</summary>
    Task<List<CompanyMembership>> GetActiveListByUserIdAcrossTenantsAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Counts the active owners of a company, whatever the current tenant is.</summary>
    Task<int> GetActiveOwnerCountAsync(Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>Every membership of a company, active or not, whatever the current tenant is.</summary>
    Task<List<CompanyMembership>> GetListByTenantAcrossTenantsAsync(Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>The number of active members of each given company; companies without members are left out.</summary>
    Task<Dictionary<Guid, int>> GetActiveCountsByTenantAcrossTenantsAsync(
        IReadOnlyCollection<Guid> tenantIds,
        CancellationToken cancellationToken = default);
}
