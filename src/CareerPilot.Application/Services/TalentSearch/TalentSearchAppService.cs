using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.TalentSearch;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Models.Matching;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Profiles.JobMatches;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Talent;
using CareerPilot.Talent;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;

namespace CareerPilot.Services.TalentSearch;

[Authorize]
public class TalentSearchAppService : CareerPilotAppService, ITalentSearchAppService
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IPipelineEntryRepository _pipelineEntryRepository;
    private readonly IJobRepository _jobRepository;
    private readonly TalentSearchEngine _talentSearchEngine;
    private readonly TalentContext _talentContext;
    private readonly JobMatchMapper _jobMatchMapper;

    public TalentSearchAppService(
        ICandidateRepository candidateRepository,
        IPipelineEntryRepository pipelineEntryRepository,
        IJobRepository jobRepository,
        TalentSearchEngine talentSearchEngine,
        TalentContext talentContext,
        JobMatchMapper jobMatchMapper
    )
    {
        _candidateRepository = candidateRepository;
        _pipelineEntryRepository = pipelineEntryRepository;
        _jobRepository = jobRepository;
        _talentSearchEngine = talentSearchEngine;
        _talentContext = talentContext;
        _jobMatchMapper = jobMatchMapper;
    }

    [Authorize(CandidatePermissions.Search)]
    public async Task<TalentSearchResultDto> SearchAsync(TalentSearchDto input, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var criteria = new MatchJob(
            TalentConstants.SearchJobTitle,
            Clean(input.RequiredSkills),
            Clean(input.PreferredSkills),
            Clean(input.LanguageRequirements),
            input.MinimumExperienceYears,
            Location: null,
            WorkMode: default,
            EmploymentType: default);

        return await SearchAsync(
            actor, HasCriteria(criteria) ? criteria : null, input.Text, input.Tag, input.IncludeArchived, candidateIds: null,
            input.SkipCount, input.MaxResultCount, cancellationToken);
    }

    [Authorize(CandidatePermissions.Search)]
    public async Task<TalentSearchResultDto> SearchForJobAsync(Guid jobId, TalentJobSearchDto input, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var job = await _jobRepository.FindCompanyAsync(jobId, cancellationToken)
                  ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
        var criteria = _jobMatchMapper.ToMatchJob(job);
        if (!HasCriteria(criteria))
        {
            throw new BusinessException(ExceptionCodes.TalentSearch.JobHasNoCriteria);
        }

        var candidateIds = input.PipelineOnly ? await _pipelineEntryRepository.GetCandidateIdsByJobAsync(job.Id, cancellationToken) : null;
        return await SearchAsync(
            actor, criteria, text: null, input.Tag, input.IncludeArchived, candidateIds, input.SkipCount, input.MaxResultCount, cancellationToken);
    }

    private async Task<TalentSearchResultDto> SearchAsync(
        TalentActor actor,
        MatchJob? criteria,
        string? text,
        string? tag,
        bool includeArchived,
        IReadOnlyCollection<Guid>? candidateIds,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken
    )
    {
        if (criteria is null && string.IsNullOrWhiteSpace(text))
        {
            throw new BusinessException(ExceptionCodes.TalentSearch.InvalidInput);
        }

        tag = string.IsNullOrWhiteSpace(tag) ? null : tag.Trim();
        var pool = await _candidateRepository.GetSearchPoolAsync(
            includeArchived, tag, candidateIds, TalentConstants.MaxSearchedCandidates + 1, cancellationToken);
        var truncated = pool.Count > TalentConstants.MaxSearchedCandidates;
        List<Candidate> compared = truncated ? pool.Take(TalentConstants.MaxSearchedCandidates).ToList() : pool;

        var outcome = await _talentSearchEngine.SearchAsync(actor.TenantId, compared, criteria, text, cancellationToken);

        // Only the size of the search is recorded: search words can be personal and stay out of the trail.
        await _talentContext.AuditAsync(
            actor, candidateId: null, TalentAuditAction.Searched, details: $"compared={compared.Count}", cancellationToken: cancellationToken);

        return new TalentSearchResultDto(
            outcome.Items.Count,
            outcome.Items.Skip(skipCount).Take(maxResultCount).ToList(),
            compared.Count,
            truncated,
            outcome.TextMode,
            outcome.SemanticMatchingUsed);
    }

    private static bool HasCriteria(MatchJob criteria)
    {
        return criteria.RequiredSkills.Count + criteria.PreferredSkills.Count + criteria.LanguageRequirements.Count > 0
               || criteria.MinimumExperienceYears is not null;
    }

    private static IReadOnlyList<string> Clean(IEnumerable<string>? values)
    {
        return (values ?? [])
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
