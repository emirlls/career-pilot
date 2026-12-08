using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Consents;
using CareerPilot.Enums;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.Consents;

public class EfCoreUserConsentRepository
    : EfCoreRepository<ICareerPilotDbContext, UserConsent, Guid>, IUserConsentRepository
{
    public EfCoreUserConsentRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<UserConsent?> FindByUserAsync(Guid userId, ConsentType type, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(c => c.UserId == userId && c.Type == type, GetCancellationToken(cancellationToken));
    }

    public async Task<List<UserConsent>> GetListByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Type)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
