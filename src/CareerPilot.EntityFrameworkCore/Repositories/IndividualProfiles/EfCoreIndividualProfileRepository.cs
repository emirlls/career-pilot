using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.IndividualProfiles;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Extensions;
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

    public override async Task<IQueryable<IndividualProfile>> WithDetailsAsync()
    {
        return (await GetQueryableAsync()).IncludeDetails();
    }

    public async Task<IndividualProfile?> FindByUserIdAsync(
        Guid userId,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .IncludeDetails(includeDetails)
            .FirstOrDefaultAsync(p => p.UserId == userId, GetCancellationToken(cancellationToken));
    }
}
