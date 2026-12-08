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
using CareerPilot.Enums;

namespace CareerPilot.Repositories.Talent;

public class EfCoreCandidateResumeRepository : EfCoreRepository<ICareerPilotDbContext, CandidateResume, Guid>, ICandidateResumeRepository
{
    public EfCoreCandidateResumeRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<CandidateResume?> FindOfCandidateAsync(Guid id, Guid candidateId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(r => r.Id == id && r.CandidateId == candidateId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<CandidateResume>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(r => r.CandidateId == candidateId)
            .OrderByDescending(r => r.Version)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<int> GetLatestVersionAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(r => r.CandidateId == candidateId)
            .MaxAsync(r => (int?)r.Version, GetCancellationToken(cancellationToken)) ?? 0;
    }

    public async Task<List<Guid>> GetCandidateIdsWithResumeAsync(
        IReadOnlyCollection<Guid> candidateIds,
        CancellationToken cancellationToken = default
    )
    {
        if (candidateIds.Count == 0)
        {
            return [];
        }

        return await (await GetQueryableAsync())
            .Where(r => candidateIds.Contains(r.CandidateId))
            .Select(r => r.CandidateId)
            .Distinct()
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<CandidateResume>> GetListByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await (await GetQueryableAsync())
            .Where(r => ids.Contains(r.Id))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<CandidateResume?> FindNextParseDueAsync(DateTime now, DateTime staleBefore, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(r => (r.ParseStatus == ResumeParseStatus.Pending && r.NextAttemptAt <= now)
                        || (r.ParseStatus == ResumeParseStatus.Processing && r.StartedAt <= staleBefore))
            .OrderBy(r => r.NextAttemptAt)
            .ThenBy(r => r.CreationTime)
            .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<CandidateResume?> FindNextIndexDueAsync(DateTime now, DateTime staleBefore, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(r => (r.IndexStatus == CandidateIndexStatus.Pending && r.IndexNextAttemptAt <= now)
                        || (r.IndexStatus == CandidateIndexStatus.Processing && r.IndexStartedAt <= staleBefore))
            .OrderBy(r => r.IndexNextAttemptAt)
            .ThenBy(r => r.CreationTime)
            .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
    }
}
