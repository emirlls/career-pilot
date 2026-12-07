using CareerPilot.Entities.Companies;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Repositories.Companies;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Repositories.Companies;

public sealed class EfCoreCompanyInvitationRepository
    : EfCoreRepository<ICareerPilotDbContext, CompanyInvitation, Guid>, ICompanyInvitationRepository
{
    private readonly IDataFilter<IMultiTenant> _multiTenantFilter;

    public EfCoreCompanyInvitationRepository(
        IDbContextProvider<ICareerPilotDbContext> dbContextProvider,
        IDataFilter<IMultiTenant> multiTenantFilter) : base(dbContextProvider)
    {
        _multiTenantFilter = multiTenantFilter;
    }

    public async Task<CompanyInvitation?> FindByTokenHashAcrossTenantsAsync(
        string tokenHash, CancellationToken cancellationToken = default)
    {
        using (_multiTenantFilter.Disable())
        {
            return await (await GetQueryableAsync())
                .FirstOrDefaultAsync(invitation => invitation.TokenHash == tokenHash,
                    GetCancellationToken(cancellationToken));
        }
    }
}
