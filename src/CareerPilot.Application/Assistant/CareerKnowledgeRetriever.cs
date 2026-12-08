using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Enums;
using CareerPilot.Matching;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Assistant;

/// <summary>
/// Finds the passages of the user's own sources closest to a question. Passage vectors are stored and reused; the
/// question is embedded for the search only. When the embedding model stays unavailable (or answers badly) the
/// search falls back to comparing words, and the answer says which search was used.
/// </summary>
public class CareerKnowledgeRetriever : ITransientDependency
{
    private readonly CareerKnowledgeSourceLoader _careerKnowledgeSourceLoader;
    private readonly EmbeddingIndexer _embeddingIndexer;
    private readonly IEmbeddingProvider _iEmbeddingProvider;
    private readonly CareerAssistantOptions _options;

    public ILogger<CareerKnowledgeRetriever> Logger { get; set; } = NullLogger<CareerKnowledgeRetriever>.Instance;

    public CareerKnowledgeRetriever(
        CareerKnowledgeSourceLoader careerKnowledgeSourceLoader,
        EmbeddingIndexer embeddingIndexer,
        IEmbeddingProvider embeddingProvider,
        IOptions<CareerAssistantOptions> options
    )
    {
        _careerKnowledgeSourceLoader = careerKnowledgeSourceLoader;
        _embeddingIndexer = embeddingIndexer;
        _iEmbeddingProvider = embeddingProvider;
        _options = options.Value;
    }

    /// <param name="allowLexicalFallback">
    /// Whether a transient embedding failure falls back to the word search; otherwise it is returned so the task is retried.
    /// </param>
    public async Task<RetrievalResult> RetrieveAsync(
        Guid? tenantId,
        Guid userId,
        string question,
        bool allowLexicalFallback,
        CancellationToken cancellationToken = default
    )
    {
        var sources = await _careerKnowledgeSourceLoader.LoadAsync(userId, cancellationToken);
        if (sources.Count == 0)
        {
            return RetrievalResult.NoSources();
        }

        var semantic = await SearchSemanticAsync(tenantId, userId, question, sources, cancellationToken);
        if (semantic.Failure is null)
        {
            return semantic;
        }

        if (semantic.Failure.IsTransient && !allowLexicalFallback)
        {
            return semantic;
        }

        Logger.LogWarning("Career assistant falls back to the word search ({FailureCode}).", semantic.Failure.Code);
        return SearchLexical(question, sources);
    }

    private async Task<RetrievalResult> SearchSemanticAsync(
        Guid? tenantId,
        Guid userId,
        string question,
        IReadOnlyList<KnowledgeSource> sources,
        CancellationToken cancellationToken
    )
    {
        var model = await _embeddingIndexer.GetModelAsync(cancellationToken);
        if (!model.Succeeded)
        {
            return RetrievalResult.Failed(model.Failure!);
        }

        var candidates = new List<(KnowledgeSource Source, KnowledgePassage Passage, float[] Vector)>();
        foreach (var source in sources)
        {
            var indexed = await _embeddingIndexer.EnsureAsync(
                new EmbeddingIndexer.EmbeddingScope(tenantId, userId, source.EmbeddingType, source.SourceId),
                model,
                EmbeddingConstants.DocumentInputType,
                source.Passages.ToDictionary(p => p.ContentHash, p => p.Text),
                cancellationToken);
            if (!indexed.Succeeded)
            {
                return RetrievalResult.Failed(indexed.Failure!);
            }

            candidates.AddRange(source.Passages.Select(p => (source, p, indexed.Vectors![p.ContentHash])));
        }

        var embedded = await _iEmbeddingProvider.EmbedAsync(
            new EmbeddingRequest(EmbeddingConstants.QuestionInputType, [question]), cancellationToken);
        if (!embedded.Succeeded)
        {
            return RetrievalResult.Failed(embedded.Failure!);
        }

        // The question must be in the same vector space as the stored passages.
        if (embedded.ModelName != model.ModelName || embedded.InputVersion != model.InputVersion)
        {
            return RetrievalResult.Failed(LocalAiResponseClassifier.Unavailable);
        }

        var questionVector = embedded.Vectors![0];
        var threshold = _options.GetMinSourceSimilarity();
        var passages = candidates
            .Select((c, index) => (Hit: new RetrievedPassage(c.Source, c.Passage, SemanticSearch.Cosine(questionVector, c.Vector)), Index: index))
            .Where(c => c.Hit.Score >= threshold)
            .OrderByDescending(c => c.Hit.Score)
            .ThenBy(c => c.Index)
            .Take(_options.GetMaxSources())
            .Select(c => c.Hit)
            .ToList();

        return new RetrievalResult(AssistantRetrievalMode.Semantic, passages, null);
    }

    private RetrievalResult SearchLexical(string question, IReadOnlyList<KnowledgeSource> sources)
    {
        var terms = LexicalSearch.Terms(question);
        var threshold = _options.GetMinLexicalOverlap();
        var passages = sources
            .SelectMany(s => s.Passages.Select(p => (Source: s, Passage: p)))
            .Select((c, index) => (Hit: new RetrievedPassage(c.Source, c.Passage, LexicalSearch.Overlap(terms, c.Passage.Text)), Index: index))
            .Where(c => c.Hit.Score > 0 && c.Hit.Score >= threshold)
            .OrderByDescending(c => c.Hit.Score)
            .ThenBy(c => c.Index)
            .Take(_options.GetMaxSources())
            .Select(c => c.Hit)
            .ToList();

        return new RetrievalResult(AssistantRetrievalMode.Lexical, passages, null);
    }
}
