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
using Volo.Abp.MultiTenancy;
using Volo.Abp.Linq;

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

    public async Task<List<Candidate>> GetListAcrossTenantsAsync(
        string? filter,
        Guid? tenantId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    )
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetFilteredQueryAsync(filter, null, null))
                .WhereIf(tenantId.HasValue, c => c.TenantId == tenantId)
                .OrderByDescending(c => c.CreationTime)
                .Skip(skipCount)
                .Take(maxResultCount)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<long> GetCountAcrossTenantsAsync(string? filter, Guid? tenantId, CancellationToken cancellationToken = default)
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetFilteredQueryAsync(filter, null, null))
                .WhereIf(tenantId.HasValue, c => c.TenantId == tenantId)
                .LongCountAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<Dictionary<Guid, long>> GetCountsByTenantAcrossTenantsAsync(
        IReadOnlyCollection<Guid> tenantIds,
        CancellationToken cancellationToken = default
    )
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetQueryableAsync())
                .Where(c => c.TenantId != null && tenantIds.Contains(c.TenantId.Value))
                .GroupBy(c => c.TenantId!.Value)
                .Select(g => new { TenantId = g.Key, Count = g.LongCount() })
                .ToDictionaryAsync(x => x.TenantId, x => x.Count, GetCancellationToken(cancellationToken));
        }
    }

    public async Task<Candidate?> FindAcrossTenantsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using (DataFilter.Disable<IMultiTenant>())
        {
            return await (await GetQueryableAsync()).FirstOrDefaultAsync(c => c.Id == id, GetCancellationToken(cancellationToken));
        }
    }

    public async Task<Candidate?> FindByApplicantAsync(Guid applicantUserId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(c => c.ApplicantUserId == applicantUserId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<Candidate>> GetListByApplicantAsync(Guid applicantUserId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(c => c.ApplicantUserId == applicantUserId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
