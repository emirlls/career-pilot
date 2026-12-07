using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.IndividualProfiles;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.IndividualProfiles;

public class EfCoreIndividualProfileRepository
    : EfCoreRepository<ICareerPilotDbContext, IndividualProfile, Guid>, IIndividualProfileRepository
{
    public EfCoreIndividualProfileRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<IndividualProfile?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(p => p.UserId == userId, GetCancellationToken(cancellationToken));
    }
}
