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

public class EfCoreTextEmbeddingRepository
    : EfCoreRepository<ICareerPilotDbContext, TextEmbedding, Guid>, ITextEmbeddingRepository
{
    public EfCoreTextEmbeddingRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<TextEmbedding>> GetScopedListAsync(
        Guid ownerUserId,
        EmbeddingSourceType sourceType,
        Guid sourceId,
        string modelName,
        string inputVersion,
        IReadOnlyCollection<string> contentHashes,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(e => e.OwnerUserId == ownerUserId
                        && e.SourceType == sourceType
                        && e.SourceId == sourceId
                        && e.ModelName == modelName
                        && e.InputVersion == inputVersion
                        && contentHashes.Contains(e.ContentHash))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<TextEmbedding>> GetCompanyListAsync(
        Guid tenantId,
        EmbeddingSourceType sourceType,
        IReadOnlyCollection<Guid> sourceIds,
        string modelName,
        string inputVersion,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(e => e.TenantId == tenantId
                        && e.SourceType == sourceType
                        && sourceIds.Contains(e.SourceId)
                        && e.ModelName == modelName
                        && e.InputVersion == inputVersion)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task DeleteStaleAsync(
        Guid ownerUserId,
        EmbeddingSourceType sourceType,
        Guid sourceId,
        string modelName,
        string inputVersion,
        IReadOnlyCollection<string> keptContentHashes,
        CancellationToken cancellationToken = default
    )
    {
        await (await GetQueryableAsync())
            .Where(e => e.OwnerUserId == ownerUserId
                        && e.SourceType == sourceType
                        && e.SourceId == sourceId
                        && (e.ModelName != modelName || e.InputVersion != inputVersion || !keptContentHashes.Contains(e.ContentHash)))
            .ExecuteDeleteAsync(GetCancellationToken(cancellationToken));
    }

    public async Task DeleteBySourceAsync(EmbeddingSourceType sourceType, Guid sourceId, CancellationToken cancellationToken = default)
    {
        await (await GetQueryableAsync())
            .Where(e => e.SourceType == sourceType && e.SourceId == sourceId)
            .ExecuteDeleteAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<int> DeleteAllOwnedAsync(Guid ownerUserId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(e => e.OwnerUserId == ownerUserId)
            .ExecuteDeleteAsync(GetCancellationToken(cancellationToken));
    }
}
