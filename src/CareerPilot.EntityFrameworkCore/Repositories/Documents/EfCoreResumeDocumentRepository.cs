using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Documents;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.Documents;

public class EfCoreResumeDocumentRepository
    : EfCoreRepository<ICareerPilotDbContext, ResumeDocument, Guid>, IResumeDocumentRepository
{
    public EfCoreResumeDocumentRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<ResumeDocument?> FindOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<ResumeDocument>> GetOwnedListAsync(
        Guid userId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.UploadedAt)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<ResumeDocument?> FindDefaultAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(d => d.UserId == userId && d.IsDefault, GetCancellationToken(cancellationToken));
    }

    public async Task<ResumeDocument?> FindLatestOwnedAsync(Guid userId, Guid excludedId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(d => d.UserId == userId && d.Id != excludedId)
            .OrderByDescending(d => d.UploadedAt)
            .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetOwnedCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).LongCountAsync(d => d.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<ResumeDocument>> GetAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(d => d.UserId == userId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
