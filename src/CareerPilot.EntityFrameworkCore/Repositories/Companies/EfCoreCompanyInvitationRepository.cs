using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Companies;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Repositories.Companies;

public class EfCoreCompanyInvitationRepository
    : EfCoreRepository<ICareerPilotDbContext, CompanyInvitation, Guid>, ICompanyInvitationRepository
{
    public EfCoreCompanyInvitationRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<CompanyInvitation?> FindByTokenHashAcrossTenantsAsync(
        string tokenHash,
        CancellationToken cancellationToken = default
    )
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetQueryableAsync())
                .FirstOrDefaultAsync(i => i.TokenHash == tokenHash, GetCancellationToken(cancellationToken));
        }
    }
}
