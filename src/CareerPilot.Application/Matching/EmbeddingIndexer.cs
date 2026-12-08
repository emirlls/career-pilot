using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Entities.Matching;
using CareerPilot.Enums;
using CareerPilot.Repositories.Matching;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Uow;

namespace CareerPilot.Matching;

/// <summary>
/// Gives the vectors of a source's texts, computing only what is not stored yet. Vectors are kept per owner and
/// source and tied to the model and input version that made them; when either changes, the old ones are replaced.
/// Model calls run outside any transaction; reads and writes use short units of work.
/// </summary>
public class EmbeddingIndexer : ITransientDependency
{
    private readonly ITextEmbeddingRepository _iTextEmbeddingRepository;
    private readonly IEmbeddingProvider _iEmbeddingProvider;
    private readonly IUnitOfWorkManager _iUnitOfWorkManager;
    private readonly IGuidGenerator _iGuidGenerator;

    public EmbeddingIndexer(
        ITextEmbeddingRepository textEmbeddingRepository,
        IEmbeddingProvider embeddingProvider,
        IUnitOfWorkManager unitOfWorkManager,
        IGuidGenerator guidGenerator
    )
    {
        _iTextEmbeddingRepository = textEmbeddingRepository;
        _iEmbeddingProvider = embeddingProvider;
        _iUnitOfWorkManager = unitOfWorkManager;
        _iGuidGenerator = guidGenerator;
    }

    public async Task<EmbeddingModelInfo> GetModelAsync(CancellationToken cancellationToken = default)
    {
        return await _iEmbeddingProvider.GetModelAsync(cancellationToken);
    }

    /// <param name="texts">Content hash → text; every text gets a vector or the call fails.</param>
    public async Task<IndexResult> EnsureAsync(
        EmbeddingScope scope,
        EmbeddingModelInfo model,
        string inputType,
        IReadOnlyDictionary<string, string> texts,
        CancellationToken cancellationToken = default
    )
    {
        var vectors = new Dictionary<string, float[]>();
        if (texts.Count == 0)
        {
            return IndexResult.Success(vectors);
        }

        var hashes = texts.Keys.ToList();
        using (var unitOfWork = _iUnitOfWorkManager.Begin(requiresNew: true, isTransactional: false))
        {
            var stored = await _iTextEmbeddingRepository.GetScopedListAsync(
                scope.OwnerUserId, scope.SourceType, scope.SourceId, model.ModelName!, model.InputVersion!, hashes, cancellationToken);
            foreach (var embedding in stored)
            {
                vectors[embedding.ContentHash] = embedding.Vector;
            }

            await unitOfWork.CompleteAsync(cancellationToken);
        }

        var created = new List<TextEmbedding>();
        foreach (var batch in hashes.Where(h => !vectors.ContainsKey(h)).Chunk(EmbeddingConstants.MaxInputsPerRequest))
        {
            var result = await _iEmbeddingProvider.EmbedAsync(new EmbeddingRequest(inputType, batch.Select(h => texts[h]).ToList()), cancellationToken);
            if (!result.Succeeded)
            {
                return IndexResult.Failed(result.Failure!);
            }

            // The runtime switched models between the two calls: these vectors would not be comparable.
            if (result.ModelName != model.ModelName || result.InputVersion != model.InputVersion)
            {
                return IndexResult.Failed(LocalAiResponseClassifier.Unavailable);
            }

            for (var i = 0; i < batch.Length; i++)
            {
                vectors[batch[i]] = result.Vectors![i];
                created.Add(new TextEmbedding(_iGuidGenerator.Create(), scope.TenantId, scope.OwnerUserId, scope.SourceType,
                    scope.SourceId, batch[i], model.ModelName!, model.InputVersion!, result.Vectors[i]));
            }
        }

        using (var unitOfWork = _iUnitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
        {
            await _iTextEmbeddingRepository.DeleteStaleAsync(
                scope.OwnerUserId, scope.SourceType, scope.SourceId, model.ModelName!, model.InputVersion!, hashes, cancellationToken);
            await _iTextEmbeddingRepository.InsertManyAsync(created, autoSave: true, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
        }

        return IndexResult.Success(vectors);
    }

    public sealed record EmbeddingScope(Guid? TenantId, Guid OwnerUserId, EmbeddingSourceType SourceType, Guid SourceId);

    public sealed record IndexResult(IReadOnlyDictionary<string, float[]>? Vectors, AiServiceFailure? Failure)
    {
        public bool Succeeded => Failure is null;

        public static IndexResult Success(IReadOnlyDictionary<string, float[]> vectors) => new(vectors, null);

        public static IndexResult Failed(AiServiceFailure failure) => new(null, failure);
    }
}
