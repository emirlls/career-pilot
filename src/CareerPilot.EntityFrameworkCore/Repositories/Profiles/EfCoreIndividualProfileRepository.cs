using CareerPilot.Entities.Profiles;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Repositories.Profiles;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.Profiles;

public sealed class EfCoreIndividualProfileRepository
    : EfCoreRepository<ICareerPilotDbContext, IndividualProfile, Guid>, IIndividualProfileRepository
{
    public EfCoreIndividualProfileRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<IndividualProfile?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await (await GetQueryableAsync())
            .FirstOrDefaultAsync(profile => profile.UserId == userId, GetCancellationToken(cancellationToken));
}
