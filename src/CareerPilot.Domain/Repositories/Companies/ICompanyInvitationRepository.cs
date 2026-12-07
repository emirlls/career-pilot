using CareerPilot.Entities.Companies;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Companies;

public interface ICompanyInvitationRepository : IRepository<CompanyInvitation, Guid>
{
    Task<CompanyInvitation?> FindByTokenHashAcrossTenantsAsync(string tokenHash, CancellationToken cancellationToken = default);
}
