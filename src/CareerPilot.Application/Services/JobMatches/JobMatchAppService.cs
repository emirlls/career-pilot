using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Entities.Documents;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Matching;
using CareerPilot.Enums;
using CareerPilot.Managers.Consents;
using CareerPilot.Models.Matching;
using CareerPilot.Permissions.JobMatches;
using CareerPilot.Profiles.Documents;
using CareerPilot.Profiles.JobMatches;
using CareerPilot.Repositories.Documents;
using CareerPilot.Repositories.IndividualProfiles;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Matching;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Users;

namespace CareerPilot.Services.JobMatches;

[Authorize]
public class JobMatchAppService : CareerPilotAppService, IJobMatchAppService
{
    private readonly IJobMatchRepository _jobMatchRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IResumeDocumentRepository _resumeDocumentRepository;
    private readonly IResumeParseRepository _resumeParseRepository;
    private readonly IIndividualProfileRepository _individualProfileRepository;
    private readonly ConsentManager _consentManager;
    private readonly ResumeParseMapper _resumeParseMapper;
    private readonly JobMatchMapper _jobMatchMapper;

    public JobMatchAppService(
        IJobMatchRepository jobMatchRepository,
        IJobRepository jobRepository,
        IResumeDocumentRepository resumeDocumentRepository,
        IResumeParseRepository resumeParseRepository,
        IIndividualProfileRepository individualProfileRepository,
        ConsentManager consentManager,
        ResumeParseMapper resumeParseMapper,
        JobMatchMapper jobMatchMapper
    )
    {
        _jobMatchRepository = jobMatchRepository;
        _jobRepository = jobRepository;
        _resumeDocumentRepository = resumeDocumentRepository;
        _resumeParseRepository = resumeParseRepository;
        _individualProfileRepository = individualProfileRepository;
        _consentManager = consentManager;
        _resumeParseMapper = resumeParseMapper;
        _jobMatchMapper = jobMatchMapper;
    }

    [Authorize(JobMatchPermissions.Create)]
    public async Task<JobMatchDto> CreatePersonalAsync(Guid jobId, JobMatchCreateDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await _consentManager.EnsureGrantedAsync(userId, ConsentType.AiProcessing, cancellationToken);

        var job = await _jobRepository.FindPersonalAsync(jobId, userId, cancellationToken)
                  ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
        var request = await PrepareAsync(userId, job, input.ResumeDocumentId, cancellationToken);

        return _jobMatchMapper.ToDto(await QueueAsync(job.TenantId, userId, job.Id, request, cancellationToken));
    }

    [Authorize(JobMatchPermissions.Create)]
    public async Task<JobMatchDto> CreatePublishedAsync(Guid jobId, JobMatchCreateDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await _consentManager.EnsureGrantedAsync(userId, ConsentType.AiProcessing, cancellationToken);

        var job = await _jobRepository.FindPublishedAcrossTenantsAsync(jobId, Clock.Now, cancellationToken)
                  ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
        var request = await PrepareAsync(userId, job, input.ResumeDocumentId, cancellationToken);

        var earlier = (await _jobMatchRepository.GetReusableAsync(
                userId, job.Id, request.ResumeParseId, JobMatchConstants.ScoringVersion, cancellationToken))
            .FirstOrDefault(m => _jobMatchMapper.HasSameInput(m, request.Input));

        // The match is the user's own data, kept outside the company: TenantId stays empty.
        return _jobMatchMapper.ToDto(earlier ?? await QueueAsync(null, userId, job.Id, request, cancellationToken));
    }

    [Authorize(JobMatchPermissions.Default)]
    public async Task<JobMatchDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _jobMatchMapper.ToDto(await GetOwnedAsync(id, cancellationToken));
    }

    [Authorize(JobMatchPermissions.Default)]
    public async Task<PagedResultDto<JobMatchDto>> GetListAsync(JobMatchListInput input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var totalCount = await _jobMatchRepository.GetOwnedCountAsync(userId, input.JobId, input.ResumeDocumentId, cancellationToken);
        var matches = await _jobMatchRepository.GetOwnedListAsync(
            userId, input.JobId, input.ResumeDocumentId, input.SkipCount, input.MaxResultCount, cancellationToken);

        return new PagedResultDto<JobMatchDto>(totalCount, matches.Select(_jobMatchMapper.ToDto).ToList());
    }

    [Authorize(JobMatchPermissions.Default)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _jobMatchRepository.DeleteAsync(await GetOwnedAsync(id, cancellationToken), autoSave: true, cancellationToken);
    }

    /// <summary>
    /// Checks the job has requirements and the resume an approved analysis, and takes the snapshot the match scores:
    /// without personal attributes, so later edits of the resume, profile or job do not change a queued match.
    /// </summary>
    private async Task<MatchRequest> PrepareAsync(Guid userId, Job job, Guid? resumeDocumentId, CancellationToken cancellationToken)
    {
        var matchJob = _jobMatchMapper.ToMatchJob(job);
        if (!matchJob.HasRequirements)
        {
            throw new BusinessException(ExceptionCodes.JobMatch.JobHasNoRequirements);
        }

        var document = await FindResumeAsync(userId, resumeDocumentId, cancellationToken);
        var parse = (await _resumeParseRepository.GetOwnedListByDocumentAsync(document.Id, userId, cancellationToken))
                    .FirstOrDefault(p => p.Status == ResumeParseStatus.Approved);
        var resume = _resumeParseMapper.DeserializeResult(parse?.ParsedResultJson)
                     ?? throw new BusinessException(ExceptionCodes.JobMatch.ResumeNotApproved);

        var profile = await _individualProfileRepository.FindByUserIdAsync(userId, includeDetails: false, cancellationToken);
        var input = new JobMatchInput(_jobMatchMapper.ToCandidate(resume, profile), matchJob, Clock.Now);
        return new MatchRequest(document.Id, parse!.Id, input);
    }

    private async Task<JobMatch> QueueAsync(Guid? tenantId, Guid userId, Guid jobId, MatchRequest request, CancellationToken cancellationToken)
    {
        var match = new JobMatch(
            GuidGenerator.Create(),
            tenantId,
            userId,
            jobId,
            request.ResumeDocumentId,
            request.ResumeParseId,
            _jobMatchMapper.SerializeInput(request.Input),
            Clock.Now
        );

        return await _jobMatchRepository.InsertAsync(match, autoSave: true, cancellationToken);
    }

    private async Task<ResumeDocument> FindResumeAsync(Guid userId, Guid? resumeDocumentId, CancellationToken cancellationToken)
    {
        var document = resumeDocumentId.HasValue
            ? await _resumeDocumentRepository.FindOwnedAsync(resumeDocumentId.Value, userId, cancellationToken)
            : await _resumeDocumentRepository.FindDefaultAsync(userId, cancellationToken);

        return document ?? throw new BusinessException(ExceptionCodes.ResumeDocument.NotFound);
    }

    private async Task<JobMatch> GetOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _jobMatchRepository.FindOwnedAsync(id, CurrentUser.GetId(), cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.JobMatch.NotFound);
    }

    private sealed record MatchRequest(Guid ResumeDocumentId, Guid ResumeParseId, JobMatchInput Input);
}
