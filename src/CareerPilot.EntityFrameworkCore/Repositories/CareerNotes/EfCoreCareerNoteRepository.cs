using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.CareerNotes;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.CareerNotes;

public class EfCoreCareerNoteRepository : EfCoreRepository<ICareerPilotDbContext, CareerNote, Guid>, ICareerNoteRepository
{
    public EfCoreCareerNoteRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<CareerNote?> FindOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<CareerNote>> GetOwnedListAsync(
        Guid userId,
        Guid? jobId,
        string? filter,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetOwnedQueryAsync(userId, jobId, filter))
            .OrderByDescending(n => n.LastModificationTime ?? n.CreationTime)
            .ThenByDescending(n => n.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetOwnedCountAsync(Guid userId, Guid? jobId = null, string? filter = null, CancellationToken cancellationToken = default)
    {
        return await (await GetOwnedQueryAsync(userId, jobId, filter)).LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<CareerNote>> GetAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(n => n.UserId == userId)
            .OrderBy(n => n.CreationTime)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task DetachJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        await (await GetQueryableAsync())
            .IgnoreQueryFilters()
            .Where(n => n.JobId == jobId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(n => n.JobId, (Guid?)null), GetCancellationToken(cancellationToken));
    }

    private async Task<IQueryable<CareerNote>> GetOwnedQueryAsync(Guid userId, Guid? jobId, string? filter)
    {
        var pattern = string.IsNullOrWhiteSpace(filter) ? null : $"%{filter.Trim().ToLowerInvariant()}%";
        return (await GetQueryableAsync())
            .Where(n => n.UserId == userId)
            .WhereIf(jobId.HasValue, n => n.JobId == jobId)
            .WhereIf(pattern is not null, n => EF.Functions.Like(n.Title.ToLower(), pattern!) || EF.Functions.Like(n.Content.ToLower(), pattern!));
    }
}
