using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Assistant;
using CareerPilot.Constants;
using CareerPilot.Dtos.TalentSearch;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Matching;
using CareerPilot.Models.Matching;
using CareerPilot.Profiles.Candidates;
using CareerPilot.Profiles.JobMatches;
using CareerPilot.Repositories.Matching;
using CareerPilot.Repositories.Talent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Timing;

namespace CareerPilot.Talent;

/// <summary>
/// Compares company candidates with structured criteria and/or free text and explains every result. Only approved
/// resumes are compared, with the same explainable calculator as personal matches (personal attributes never reach
/// it, and the candidate's own job preferences are not compared). Skills and text are compared by meaning with the
/// vectors stored when a resume was approved; when the embedding model or a candidate's vectors are missing, the
/// result says so and falls back to names and words. Nothing is filtered out or rejected: the order only helps a
/// person review candidates.
/// </summary>
public class TalentSearchEngine : ITransientDependency
{
    private readonly ICandidateResumeRepository _candidateResumeRepository;
    private readonly ITextEmbeddingRepository _textEmbeddingRepository;
    private readonly IEmbeddingProvider _embeddingProvider;
    private readonly JobMatchCalculator _jobMatchCalculator;
    private readonly JobMatchMapper _jobMatchMapper;
    private readonly CandidateMapper _candidateMapper;
    private readonly IClock _clock;

    public ILogger<TalentSearchEngine> Logger { get; set; } = NullLogger<TalentSearchEngine>.Instance;

    public TalentSearchEngine(
        ICandidateResumeRepository candidateResumeRepository,
        ITextEmbeddingRepository textEmbeddingRepository,
        IEmbeddingProvider embeddingProvider,
        JobMatchCalculator jobMatchCalculator,
        JobMatchMapper jobMatchMapper,
        CandidateMapper candidateMapper,
        IClock clock
    )
    {
        _candidateResumeRepository = candidateResumeRepository;
        _textEmbeddingRepository = textEmbeddingRepository;
        _embeddingProvider = embeddingProvider;
        _jobMatchCalculator = jobMatchCalculator;
        _jobMatchMapper = jobMatchMapper;
        _candidateMapper = candidateMapper;
        _clock = clock;
    }

    /// <param name="criteria">Structured requirements; <c>null</c> for a text-only search.</param>
    /// <param name="text">Free text; <c>null</c> when only criteria are given.</param>
    public async Task<TalentSearchOutcome> SearchAsync(
        Guid tenantId,
        IReadOnlyList<Candidate> candidates,
        MatchJob? criteria,
        string? text,
        CancellationToken cancellationToken = default
    )
    {
        text = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        var (profiles, withUnapprovedResume) = await LoadProfilesAsync(candidates, cancellationToken);
        var skills = criteria is null
            ? []
            : criteria.RequiredSkills.Concat(criteria.PreferredSkills)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToList();

        var queries = profiles.Count == 0 || (skills.Count == 0 && text is null)
            ? null
            : await EmbedQueriesAsync(skills, text, cancellationToken);
        var items = new List<TalentSearchItemDto>();
        var semanticUsed = false;

        foreach (var batch in candidates.Chunk(TalentConstants.SearchVectorBatchSize))
        {
            var vectors = await LoadVectorsAsync(tenantId, batch, profiles, queries, cancellationToken);
            foreach (var candidate in batch)
            {
                profiles.TryGetValue(candidate.Id, out var profile);
                var indexed = profile is not null && vectors.TryGetValue(profile.Resume.Id, out var passages) ? passages : null;
                semanticUsed |= indexed is not null && skills.Count > 0;
                items.Add(profile is null
                    ? BuildWithoutResume(candidate, withUnapprovedResume.Contains(candidate.Id))
                    : BuildItem(candidate, profile, indexed, criteria, text, queries));
            }
        }

        var textMode = text is null
            ? TalentTextSearchMode.None
            : queries?.Text is not null ? TalentTextSearchMode.Semantic : TalentTextSearchMode.Lexical;
        return new TalentSearchOutcome(Order(items), textMode, semanticUsed);
    }

    /// <returns>The approved resume of each candidate that has one, and which of the others have an unapproved version.</returns>
    private async Task<(Dictionary<Guid, CandidateProfile> Profiles, HashSet<Guid> WithUnapprovedResume)> LoadProfilesAsync(IReadOnlyList<Candidate> candidates, CancellationToken cancellationToken)
    {
        var resumeIds = candidates.Where(c => c.CurrentResumeId.HasValue).Select(c => c.CurrentResumeId!.Value).ToList();
        var resumes = (await _candidateResumeRepository.GetListByIdsAsync(resumeIds, cancellationToken))
            .Where(r => r.ParseStatus == ResumeParseStatus.Approved)
            .ToDictionary(r => r.Id);

        var profiles = new Dictionary<Guid, CandidateProfile>();
        foreach (var candidate in candidates)
        {
            if (candidate.CurrentResumeId is not { } resumeId
                || !resumes.TryGetValue(resumeId, out var resume)
                || _candidateMapper.DeserializeResult(resume.ParsedResultJson) is not { } parsed)
            {
                continue;
            }

            var matchCandidate = _jobMatchMapper.ToCandidate(parsed, profile: null);
            profiles[candidate.Id] = new CandidateProfile(resume, matchCandidate, MatchPassageBuilder.Build(matchCandidate));
        }

        var withUnapprovedResume = (await _candidateResumeRepository.GetCandidateIdsWithResumeAsync(
            candidates.Where(c => !profiles.ContainsKey(c.Id)).Select(c => c.Id).ToList(), cancellationToken)).ToHashSet();
        return (profiles, withUnapprovedResume);
    }

    /// <summary>
    /// The query vectors. They are made for this search only and never stored. A slow or unavailable model is not an
    /// error: the search continues by names and words after <see cref="TalentConstants.SearchEmbeddingTimeoutSeconds"/>.
    /// </summary>
    private async Task<QueryVectors?> EmbedQueriesAsync(IReadOnlyList<string> skills, string? text, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(TalentConstants.SearchEmbeddingTimeoutSeconds));
        try
        {
            var model = await _embeddingProvider.GetModelAsync(timeout.Token);
            if (!model.Succeeded)
            {
                return null;
            }

            var skillVectors = new Dictionary<string, float[]>(StringComparer.Ordinal);
            foreach (var batch in skills.Chunk(EmbeddingConstants.MaxInputsPerRequest))
            {
                var result = await _embeddingProvider.EmbedAsync(new EmbeddingRequest(EmbeddingConstants.QueryInputType, batch), timeout.Token);
                if (!IsUsable(result, model, batch.Length))
                {
                    return null;
                }

                for (var i = 0; i < batch.Length; i++)
                {
                    skillVectors[batch[i]] = result.Vectors![i];
                }
            }

            float[]? textVector = null;
            if (text is not null)
            {
                var input = text.Length <= EmbeddingConstants.MaxInputCharacters ? text : text[..EmbeddingConstants.MaxInputCharacters];
                var result = await _embeddingProvider.EmbedAsync(new EmbeddingRequest(EmbeddingConstants.SearchInputType, [input]), timeout.Token);
                if (!IsUsable(result, model, 1))
                {
                    return null;
                }

                textVector = result.Vectors![0];
            }

            return new QueryVectors(model.ModelName!, model.InputVersion!, skillVectors, textVector);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            Logger.LogWarning("Candidate search continues without embeddings: the model did not answer in time.");
            return null;
        }
    }

    private static bool IsUsable(EmbeddingResult result, EmbeddingModelInfo model, int count)
    {
        return result.Succeeded
               && result.ModelName == model.ModelName
               && result.InputVersion == model.InputVersion
               && result.Vectors?.Count == count;
    }

    /// <summary>Resume id → its passages that have a stored vector of the query's model.</summary>
    private async Task<Dictionary<Guid, IReadOnlyList<(MatchPassage Passage, float[] Vector)>>> LoadVectorsAsync(
        Guid tenantId,
        IReadOnlyList<Candidate> batch,
        IReadOnlyDictionary<Guid, CandidateProfile> profiles,
        QueryVectors? queries,
        CancellationToken cancellationToken
    )
    {
        var result = new Dictionary<Guid, IReadOnlyList<(MatchPassage Passage, float[] Vector)>>();
        if (queries is null)
        {
            return result;
        }

        var batchProfiles = batch
            .Select(c => profiles.GetValueOrDefault(c.Id))
            .OfType<CandidateProfile>()
            .Where(p => p.Resume.IndexStatus == CandidateIndexStatus.Indexed)
            .ToDictionary(p => p.Resume.Id);
        if (batchProfiles.Count == 0)
        {
            return result;
        }

        var stored = await _textEmbeddingRepository.GetCompanyListAsync(
            tenantId, EmbeddingSourceType.CandidateResume, batchProfiles.Keys.ToList(), queries.ModelName, queries.InputVersion, cancellationToken);
        foreach (var group in stored.GroupBy(e => e.SourceId))
        {
            var byHash = group.GroupBy(e => e.ContentHash).ToDictionary(g => g.Key, g => g.First().Vector);
            var passages = batchProfiles[group.Key].Passages
                .Where(p => byHash.ContainsKey(p.ContentHash))
                .Select(p => (p, byHash[p.ContentHash]))
                .ToList();
            if (passages.Count > 0)
            {
                result[group.Key] = passages;
            }
        }

        return result;
    }

    /// <summary>Nothing to compare: the candidate is listed, never hidden, and the result says why it is empty.</summary>
    private static TalentSearchItemDto BuildWithoutResume(Candidate candidate, bool hasUnapprovedResume)
    {
        return new TalentSearchItemDto(
            candidate.Id, candidate.FullName, candidate.Headline, candidate.Location, candidate.GetTags(), candidate.Status,
            hasUnapprovedResume ? CandidateResumeAvailability.NotApproved : CandidateResumeAvailability.NoResume,
            null, null, null, null, [TalentConstants.Uncertainties.NoApprovedResume]);
    }

    private TalentSearchItemDto BuildItem(
        Candidate candidate,
        CandidateProfile profile,
        IReadOnlyList<(MatchPassage Passage, float[] Vector)>? indexed,
        MatchJob? criteria,
        string? text,
        QueryVectors? queries
    )
    {
        var uncertainties = new List<string>();
        var wantsSemantic = text is not null || criteria is not null && criteria.RequiredSkills.Count + criteria.PreferredSkills.Count > 0;
        if (wantsSemantic && queries is null)
        {
            uncertainties.Add(TalentConstants.Uncertainties.SemanticUnavailable);
        }
        else if (wantsSemantic && indexed is null)
        {
            uncertainties.Add(TalentConstants.Uncertainties.NotIndexed);
        }

        JobMatchReport? report = null;
        if (criteria is not null)
        {
            var hits = indexed is null || queries is null ? null : FindSkillHits(queries, indexed);
            report = _jobMatchCalculator.Calculate(
                new JobMatchInput(profile.Candidate, criteria, _clock.Now), profile.Passages, hits, evaluatePreferences: false);
            if (report.Requirements.Any(r => r.Outcome == MatchOutcome.Unknown))
            {
                uncertainties.Add(TalentConstants.Uncertainties.UnknownRequirements);
            }

            if (report.Coverage < TalentConstants.LowCoverageThreshold)
            {
                uncertainties.Add(TalentConstants.Uncertainties.LowCoverage);
            }
        }

        var relevance = text is null ? null : ScoreText(text, profile, indexed, queries?.Text);
        if (relevance?.Mode == TalentTextSearchMode.Lexical)
        {
            uncertainties.Add(TalentConstants.Uncertainties.LexicalOnly);
        }

        return new TalentSearchItemDto(
            candidate.Id, candidate.FullName, candidate.Headline, candidate.Location, candidate.GetTags(), candidate.Status,
            CandidateResumeAvailability.Approved, profile.Resume.Id, profile.Resume.IndexStatus,
            report is null ? null : _jobMatchMapper.ToReportDto(report), relevance, uncertainties);
    }

    private static Dictionary<string, SemanticHit> FindSkillHits(QueryVectors queries, IReadOnlyList<(MatchPassage Passage, float[] Vector)> indexed)
    {
        var hits = new Dictionary<string, SemanticHit>(StringComparer.Ordinal);
        foreach (var (skill, vector) in queries.Skills)
        {
            if (SemanticSearch.FindBest(vector, indexed) is { } hit)
            {
                hits[skill] = hit;
            }
        }

        return hits;
    }

    private static TextRelevanceDto ScoreText(
        string text,
        CandidateProfile profile,
        IReadOnlyList<(MatchPassage Passage, float[] Vector)>? indexed,
        float[]? textVector
    )
    {
        if (textVector is not null && indexed is not null && SemanticSearch.FindBest(textVector, indexed) is { } hit)
        {
            var similarity = Math.Round(hit.Similarity, 4);
            return new TextRelevanceDto(
                TalentTextSearchMode.Semantic, similarity, similarity >= TalentConstants.TextRelevanceThreshold, hit.Passage.Text, hit.Passage.Label);
        }

        var terms = LexicalSearch.Terms(text);
        MatchPassage? best = null;
        var bestScore = 0d;
        foreach (var passage in profile.Passages)
        {
            var score = LexicalSearch.Overlap(terms, passage.Text);
            if (score > bestScore)
            {
                (best, bestScore) = (passage, score);
            }
        }

        bestScore = Math.Round(bestScore, 4);
        return new TextRelevanceDto(
            TalentTextSearchMode.Lexical, bestScore, best is not null && bestScore >= TalentConstants.LexicalRelevanceThreshold, best?.Text, best?.Label);
    }

    /// <summary>Candidates with an approved resume first, then by the structured score, then by text relevance.</summary>
    private static List<TalentSearchItemDto> Order(IEnumerable<TalentSearchItemDto> items)
    {
        return items
            .OrderBy(i => i.ResumeAvailability == CandidateResumeAvailability.Approved ? 0 : 1)
            .ThenByDescending(i => i.Match?.OverallMatch ?? -1)
            .ThenByDescending(i => i.TextRelevance?.IsRelevant == true)
            .ThenByDescending(i => i.TextRelevance?.Score ?? -1)
            .ThenBy(i => i.FullName, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(i => i.CandidateId)
            .ToList();
    }

    private sealed record CandidateProfile(CandidateResume Resume, MatchCandidate Candidate, IReadOnlyList<MatchPassage> Passages);

    private sealed record QueryVectors(string ModelName, string InputVersion, IReadOnlyDictionary<string, float[]> Skills, float[]? Text);
}

/// <param name="Items">All compared candidates in review order.</param>
public sealed record TalentSearchOutcome(IReadOnlyList<TalentSearchItemDto> Items, TalentTextSearchMode TextMode, bool SemanticMatchingUsed);
