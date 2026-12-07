using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Documents;
using CareerPilot.Enums;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.Documents;

public class EfCoreResumeParseRepository : EfCoreRepository<ICareerPilotDbContext, ResumeParse, Guid>, IResumeParseRepository
{
    public EfCoreResumeParseRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<ResumeParse?> FindOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<ResumeParse>> GetOwnedListByDocumentAsync(
        Guid resumeDocumentId,
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(p => p.ResumeDocumentId == resumeDocumentId && p.UserId == userId)
            .OrderByDescending(p => p.Version)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<ResumeParse>> GetListByDocumentAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(p => p.ResumeDocumentId == resumeDocumentId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<ResumeParse?> FindNextDueAsync(DateTime now, DateTime staleBefore, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(p => (p.Status == ResumeParseStatus.Pending && p.NextAttemptAt <= now)
                        || (p.Status == ResumeParseStatus.Processing && p.StartedAt <= staleBefore))
            .OrderBy(p => p.NextAttemptAt)
            .ThenBy(p => p.CreationTime)
            .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
    }
}
