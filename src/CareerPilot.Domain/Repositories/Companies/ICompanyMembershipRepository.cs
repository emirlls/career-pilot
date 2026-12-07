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
}
