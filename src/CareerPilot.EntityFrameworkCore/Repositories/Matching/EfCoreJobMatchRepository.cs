using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Matching;
using CareerPilot.Enums;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.Matching;

public class EfCoreJobMatchRepository : EfCoreRepository<ICareerPilotDbContext, JobMatch, Guid>, IJobMatchRepository
{
    public EfCoreJobMatchRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<JobMatch?> FindOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<JobMatch>> GetOwnedListAsync(
        Guid userId,
        Guid? jobId,
        Guid? resumeDocumentId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    )
    {
        return await Filter(await GetQueryableAsync(), userId, jobId, resumeDocumentId)
            .OrderByDescending(m => m.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetOwnedCountAsync(Guid userId, Guid? jobId, Guid? resumeDocumentId, CancellationToken cancellationToken = default)
    {
        return await Filter(await GetQueryableAsync(), userId, jobId, resumeDocumentId)
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<JobMatch>> GetReusableAsync(
        Guid userId,
        Guid jobId,
        Guid resumeParseId,
        string scoringVersion,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(m => m.UserId == userId && m.JobId == jobId && m.ResumeParseId == resumeParseId
                        && m.ScoringVersion == scoringVersion && m.Status != JobMatchStatus.Failed)
            .OrderByDescending(m => m.CreationTime)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<JobMatch?> FindNextDueAsync(DateTime now, DateTime staleBefore, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(m => (m.Status == JobMatchStatus.Pending && m.NextAttemptAt <= now)
                        || (m.Status == JobMatchStatus.Processing && m.StartedAt <= staleBefore))
            .OrderBy(m => m.NextAttemptAt)
            .ThenBy(m => m.CreationTime)
            .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<int> DeleteByJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(m => m.JobId == jobId)
            .ExecuteDeleteAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<int> DeleteByResumeDocumentAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(m => m.ResumeDocumentId == resumeDocumentId)
            .ExecuteDeleteAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<int> DeleteAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(m => m.UserId == userId)
            .ExecuteDeleteAsync(GetCancellationToken(cancellationToken));
    }

    private static IQueryable<JobMatch> Filter(IQueryable<JobMatch> query, Guid userId, Guid? jobId, Guid? resumeDocumentId)
    {
        return query
            .Where(m => m.UserId == userId)
            .WhereIf(jobId.HasValue, m => m.JobId == jobId)
            .WhereIf(resumeDocumentId.HasValue, m => m.ResumeDocumentId == resumeDocumentId);
    }
}
