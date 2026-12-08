using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Matching;
using CareerPilot.Enums;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Matching;

/// <summary>
/// The vector store. Every read is scoped to one owner and one source and to the model and input version the
/// vectors were made with; there is no query that crosses users, so retrieval cannot leak another user's data.
/// </summary>
public interface ITextEmbeddingRepository : IRepository<TextEmbedding, Guid>
{
    Task<List<TextEmbedding>> GetScopedListAsync(
        Guid ownerUserId,
        EmbeddingSourceType sourceType,
        Guid sourceId,
        string modelName,
        string inputVersion,
        IReadOnlyCollection<string> contentHashes,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Vectors of several sources of one company (candidate resumes): scoped to that tenant explicitly, never to another.
    /// </summary>
    Task<List<TextEmbedding>> GetCompanyListAsync(
        Guid tenantId,
        EmbeddingSourceType sourceType,
        IReadOnlyCollection<Guid> sourceIds,
        string modelName,
        string inputVersion,
        CancellationToken cancellationToken = default
    );

    /// <summary>Removes the source's vectors that are no longer needed: other texts, models or input versions.</summary>
    Task DeleteStaleAsync(
        Guid ownerUserId,
        EmbeddingSourceType sourceType,
        Guid sourceId,
        string modelName,
        string inputVersion,
        IReadOnlyCollection<string> keptContentHashes,
        CancellationToken cancellationToken = default
    );

    Task DeleteBySourceAsync(EmbeddingSourceType sourceType, Guid sourceId, CancellationToken cancellationToken = default);

    /// <summary>Every vector of the user; the caller decides which data filters apply.</summary>
    Task<int> DeleteAllOwnedAsync(Guid ownerUserId, CancellationToken cancellationToken = default);
}
