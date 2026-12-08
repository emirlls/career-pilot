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

public class EfCoreCandidateRepository : EfCoreRepository<ICareerPilotDbContext, Candidate, Guid>, ICandidateRepository
{
    public EfCoreCandidateRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<Candidate>> GetPagedListAsync(
        string? filter,
        string? tag,
        CandidateStatus? status,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetFilteredQueryAsync(filter, tag, status))
            .OrderByDescending(c => c.LastModificationTime ?? c.CreationTime)
            .ThenBy(c => c.Id)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountAsync(string? filter, string? tag, CandidateStatus? status, CancellationToken cancellationToken = default)
    {
        return await (await GetFilteredQueryAsync(filter, tag, status)).LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Candidate>> GetSearchPoolAsync(
        bool includeArchived,
        string? tag,
        IReadOnlyCollection<Guid>? candidateIds,
        int maxCount,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetFilteredQueryAsync(null, tag, includeArchived ? null : CandidateStatus.Active))
            .WhereIf(candidateIds is not null, c => candidateIds!.Contains(c.Id))
            .OrderByDescending(c => c.LastModificationTime ?? c.CreationTime)
            .ThenBy(c => c.Id)
            .Take(maxCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    /// <remarks>
    /// Tags are stored as a JSON array of strings; the tag is matched as a whole quoted element, case-insensitively,
    /// so "net" does not match ".NET Core".
    /// </remarks>
    private async Task<IQueryable<Candidate>> GetFilteredQueryAsync(string? filter, string? tag, CandidateStatus? status)
    {
        var pattern = string.IsNullOrWhiteSpace(filter) ? null : $"%{filter.Trim().ToLowerInvariant()}%";
        var tagPattern = string.IsNullOrWhiteSpace(tag)
            ? null
            : $"%{System.Text.Json.JsonSerializer.Serialize(tag.Trim(), Candidate.TagsJsonOptions).ToLowerInvariant()}%";
        return (await GetQueryableAsync())
            .WhereIf(status.HasValue, c => c.Status == status)
            .WhereIf(tagPattern is not null, c => EF.Functions.Like(c.TagsJson.ToLower(), tagPattern!))
            .WhereIf(
                pattern is not null,
                c => EF.Functions.Like(c.FullName.ToLower(), pattern!)
                     || (c.Email != null && EF.Functions.Like(c.Email.ToLower(), pattern!))
                     || (c.Headline != null && EF.Functions.Like(c.Headline.ToLower(), pattern!))
                     || (c.Location != null && EF.Functions.Like(c.Location.ToLower(), pattern!)));
    }
}
