using CareerPilot.Entities.Companies;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Companies;

public interface ICompanyMembershipRepository : IRepository<CompanyMembership, Guid>
{
    Task<CompanyMembership?> FindByTenantAndUserIdAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CompanyMembership>> GetActiveListByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
