using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Entities.Documents;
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
    private readonly IJobMatchRepository _iJobMatchRepository;
    private readonly IJobRepository _iJobRepository;
    private readonly IResumeDocumentRepository _iResumeDocumentRepository;
    private readonly IResumeParseRepository _iResumeParseRepository;
    private readonly IIndividualProfileRepository _iIndividualProfileRepository;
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
        _iJobMatchRepository = jobMatchRepository;
        _iJobRepository = jobRepository;
        _iResumeDocumentRepository = resumeDocumentRepository;
        _iResumeParseRepository = resumeParseRepository;
        _iIndividualProfileRepository = individualProfileRepository;
        _consentManager = consentManager;
        _resumeParseMapper = resumeParseMapper;
        _jobMatchMapper = jobMatchMapper;
    }

    [Authorize(JobMatchPermissions.Create)]
    public async Task<JobMatchDto> CreatePersonalAsync(Guid jobId, JobMatchCreateDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await _consentManager.EnsureGrantedAsync(userId, ConsentType.AiProcessing, cancellationToken);

        var job = await _iJobRepository.FindPersonalAsync(jobId, userId, cancellationToken)
                  ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
        var matchJob = _jobMatchMapper.ToMatchJob(job);
        if (matchJob.RequiredSkills.Count == 0
            && matchJob.PreferredSkills.Count == 0
            && matchJob.LanguageRequirements.Count == 0
            && matchJob.MinimumExperienceYears is null)
        {
            throw new BusinessException(ExceptionCodes.JobMatch.JobHasNoRequirements);
        }

        var document = await FindResumeAsync(userId, input.ResumeDocumentId, cancellationToken);
        var parse = (await _iResumeParseRepository.GetOwnedListByDocumentAsync(document.Id, userId, cancellationToken))
                    .FirstOrDefault(p => p.Status == ResumeParseStatus.Approved);
        var resume = _resumeParseMapper.DeserializeResult(parse?.ParsedResultJson)
                     ?? throw new BusinessException(ExceptionCodes.JobMatch.ResumeNotApproved);

        var profile = await _iIndividualProfileRepository.FindByUserIdAsync(userId, includeDetails: false, cancellationToken);

        // A snapshot without personal attributes: later edits of the resume, profile or job do not change this match.
        var snapshot = new JobMatchInput(_jobMatchMapper.ToCandidate(resume, profile), matchJob, Clock.Now);
        var match = new JobMatch(
            GuidGenerator.Create(),
            job.TenantId,
            userId,
            job.Id,
            document.Id,
            parse!.Id,
            _jobMatchMapper.SerializeInput(snapshot),
            Clock.Now
        );

        await _iJobMatchRepository.InsertAsync(match, autoSave: true, cancellationToken);
        return _jobMatchMapper.ToDto(match);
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
        var totalCount = await _iJobMatchRepository.GetOwnedCountAsync(userId, input.JobId, input.ResumeDocumentId, cancellationToken);
        var matches = await _iJobMatchRepository.GetOwnedListAsync(
            userId, input.JobId, input.ResumeDocumentId, input.SkipCount, input.MaxResultCount, cancellationToken);

        return new PagedResultDto<JobMatchDto>(totalCount, matches.Select(_jobMatchMapper.ToDto).ToList());
    }

    [Authorize(JobMatchPermissions.Default)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _iJobMatchRepository.DeleteAsync(await GetOwnedAsync(id, cancellationToken), autoSave: true, cancellationToken);
    }

    private async Task<ResumeDocument> FindResumeAsync(Guid userId, Guid? resumeDocumentId, CancellationToken cancellationToken)
    {
        var document = resumeDocumentId.HasValue
            ? await _iResumeDocumentRepository.FindOwnedAsync(resumeDocumentId.Value, userId, cancellationToken)
            : await _iResumeDocumentRepository.FindDefaultAsync(userId, cancellationToken);

        return document ?? throw new BusinessException(ExceptionCodes.ResumeDocument.NotFound);
    }

    private async Task<JobMatch> GetOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _iJobMatchRepository.FindOwnedAsync(id, CurrentUser.GetId(), cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.JobMatch.NotFound);
    }
}
