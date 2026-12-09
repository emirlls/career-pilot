using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Talent;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.Talent;

public class EfCoreCandidateFitScoreRepository
    : EfCoreRepository<ICareerPilotDbContext, CandidateFitScore, Guid>, ICandidateFitScoreRepository
{
    public EfCoreCandidateFitScoreRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<CandidateFitScore>> GetListByJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(s => s.JobId == jobId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
