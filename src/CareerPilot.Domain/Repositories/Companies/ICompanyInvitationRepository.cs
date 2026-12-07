using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Companies;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Companies;

public interface ICompanyInvitationRepository : IRepository<CompanyInvitation, Guid>
{
    /// <summary>Looks the token up in every tenant; the caller switches to the invitation's tenant afterwards.</summary>
    Task<CompanyInvitation?> FindByTokenHashAcrossTenantsAsync(string tokenHash, CancellationToken cancellationToken = default);
}
