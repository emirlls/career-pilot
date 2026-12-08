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

public class EfCoreTalentAuditEntryRepository
    : EfCoreRepository<ICareerPilotDbContext, TalentAuditEntry, Guid>, ITalentAuditEntryRepository
{
    public EfCoreTalentAuditEntryRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<TalentAuditEntry>> GetListByCandidateAsync(
        Guid candidateId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(a => a.CandidateId == candidateId)
            .OrderByDescending(a => a.OccurredAt)
            .ThenByDescending(a => a.Id)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).LongCountAsync(a => a.CandidateId == candidateId, GetCancellationToken(cancellationToken));
    }
}
