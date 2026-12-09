using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.JobApplications;
using CareerPilot.Entities.JobApplications;
using CareerPilot.Entities.Jobs;
using CareerPilot.Enums;
using CareerPilot.Managers.Documents;
using CareerPilot.Managers.Talent;
using CareerPilot.Models.Documents;
using CareerPilot.Permissions.JobApplications;
using CareerPilot.Profiles.JobApplications;
using CareerPilot.Repositories.Documents;
using CareerPilot.Repositories.JobApplications;
using CareerPilot.Repositories.Jobs;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Users;

namespace CareerPilot.Services.JobApplications;

[Authorize]
public class JobApplicationAppService : CareerPilotAppService, IJobApplicationAppService
{
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IResumeDocumentRepository _resumeDocumentRepository;
    private readonly IResumeParseRepository _resumeParseRepository;
    private readonly ResumeDocumentManager _resumeDocumentManager;
    private readonly JobApplicantManager _jobApplicantManager;
    private readonly JobApplicationMapper _jobApplicationMapper;

    public JobApplicationAppService(
        IJobApplicationRepository jobApplicationRepository,
        IJobRepository jobRepository,
        IResumeDocumentRepository resumeDocumentRepository,
        IResumeParseRepository resumeParseRepository,
        ResumeDocumentManager resumeDocumentManager,
        JobApplicantManager jobApplicantManager,
        JobApplicationMapper jobApplicationMapper
    )
    {
        _jobApplicationRepository = jobApplicationRepository;
        _jobRepository = jobRepository;
        _resumeDocumentRepository = resumeDocumentRepository;
        _resumeParseRepository = resumeParseRepository;
        _resumeDocumentManager = resumeDocumentManager;
        _jobApplicantManager = jobApplicantManager;
        _jobApplicationMapper = jobApplicationMapper;
    }

    [Authorize(JobApplicationPermissions.Default)]
    public async Task<PagedResultDto<JobApplicationDto>> GetListAsync(
        JobApplicationListInput input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var totalCount = await _jobApplicationRepository.GetOwnedCountAsync(userId, cancellationToken);
        var applications = await _jobApplicationRepository.GetOwnedListAsync(
            userId, input.SkipCount, input.MaxResultCount, cancellationToken: cancellationToken);

        return new PagedResultDto<JobApplicationDto>(totalCount, applications.Select(_jobApplicationMapper.ToDto).ToList());
    }

    [Authorize(JobApplicationPermissions.Default)]
    public async Task<JobApplicationDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _jobApplicationMapper.ToDto(await GetOwnedAsync(id, cancellationToken));
    }

    [Authorize(JobApplicationPermissions.Manage)]
    public async Task<JobApplicationDto> CreateAsync(JobApplicationSaveDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await EnsureJobIsOwnedAsync(input.JobId, userId, cancellationToken);

        var application = new JobApplication(
            GuidGenerator.Create(),
            GuidGenerator.Create(),
            userId,
            input.JobId,
            input.Position,
            input.CompanyName,
            input.Source,
            input.JobUrl,
            input.Notes,
            input.AppliedAt,
            input.FollowUpAt,
            Clock.Now
        );
        await _jobApplicationRepository.InsertAsync(application, autoSave: true, cancellationToken);

        return _jobApplicationMapper.ToDto(application);
    }

    [Authorize(JobApplicationPermissions.Manage)]
    public async Task<JobApplicationDto> UpdateAsync(Guid id, JobApplicationSaveDto input, CancellationToken cancellationToken = default)
    {
        var application = await GetOwnedAsync(id, cancellationToken);
        if (input.JobId != application.JobId)
        {
            throw new BusinessException(ExceptionCodes.JobApplication.InvalidInput);
        }

        application.UpdateDetails(
            input.Position,
            input.CompanyName,
            input.Source,
            input.JobUrl,
            input.Notes,
            input.AppliedAt,
            input.FollowUpAt
        );
        await _jobApplicationRepository.UpdateAsync(application, autoSave: true, cancellationToken);

        return _jobApplicationMapper.ToDto(application);
    }

    [Authorize(JobApplicationPermissions.Manage)]
    public async Task<JobApplicationDto> ChangeStageAsync(
        Guid id,
        JobApplicationStageChangeDto input,
        CancellationToken cancellationToken = default
    )
    {
        var application = await GetOwnedAsync(id, cancellationToken);
        application.ChangeStage(GuidGenerator.Create(), input.Stage, Clock.Now, input.Note);
        await _jobApplicationRepository.UpdateAsync(application, autoSave: true, cancellationToken);

        return _jobApplicationMapper.ToDto(application);
    }

    [Authorize(JobApplicationPermissions.Manage)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var application = await GetOwnedAsync(id, cancellationToken);
        await _jobApplicationRepository.DeleteAsync(application, autoSave: true, cancellationToken);
    }

    /// <remarks>Personal records live in the host scope, whatever company the request selects.</remarks>
    [Authorize(JobApplicationPermissions.Manage)]
    public async Task<JobApplicationDto> ApplyAsync(Guid jobId, JobApplyDto input, CancellationToken cancellationToken = default)
    {
        if (!input.ShareResume)
        {
            throw new BusinessException(ExceptionCodes.JobApplication.ResumeSharingConsentRequired);
        }

        var userId = CurrentUser.GetId();
        var job = await _jobRepository.FindPublishedAcrossTenantsAsync(jobId, Clock.Now, cancellationToken)
                  ?? throw new BusinessException(ExceptionCodes.Job.NotFound);

        using (CurrentTenant.Change(null))
        {
            if (await _jobApplicationRepository.FindOwnedByJobAsync(userId, job.Id, cancellationToken) is not null)
            {
                throw new BusinessException(ExceptionCodes.JobApplication.AlreadyApplied);
            }

            var file = await GetApprovedResumeFileAsync(input.ResumeDocumentId, userId, cancellationToken);
            await using (file.Content)
            using (CurrentTenant.Change(job.TenantId))
            {
                await _jobApplicantManager.AddAsync(job, userId, GetApplicantName(), CurrentUser.Email, file.FileName, file.Content, cancellationToken);
            }

            var application = CreateApplication(job, userId);
            await _jobApplicationRepository.InsertAsync(application, autoSave: true, cancellationToken);
            return _jobApplicationMapper.ToDto(application);
        }
    }

    [Authorize(JobApplicationPermissions.Default)]
    public async Task<JobApplicationDto?> FindByJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        using (CurrentTenant.Change(null))
        {
            var application = await _jobApplicationRepository.FindOwnedByJobAsync(CurrentUser.GetId(), jobId, cancellationToken);
            return application is null ? null : _jobApplicationMapper.ToDto(application);
        }
    }

    private async Task<ResumeDocumentFile> GetApprovedResumeFileAsync(
        Guid resumeDocumentId,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        var document = await _resumeDocumentRepository.FindOwnedAsync(resumeDocumentId, userId, cancellationToken)
                       ?? throw new BusinessException(ExceptionCodes.ResumeDocument.NotFound);
        var parses = await _resumeParseRepository.GetOwnedListByDocumentAsync(document.Id, userId, cancellationToken);
        if (!parses.Any(p => p.Status == ResumeParseStatus.Approved))
        {
            throw new BusinessException(ExceptionCodes.JobApplication.ApprovedResumeRequired);
        }

        return await _resumeDocumentManager.GetFileAsync(document, cancellationToken);
    }

    private JobApplication CreateApplication(Job job, Guid userId)
    {
        var now = Clock.Now;
        var application = new JobApplication(
            GuidGenerator.Create(),
            GuidGenerator.Create(),
            userId,
            job.Id,
            job.Title,
            job.CompanyName,
            JobApplicationConstants.CareerPilotSource,
            jobUrl: null,
            notes: null,
            appliedAt: now,
            followUpAt: null,
            now
        );
        application.ChangeStage(GuidGenerator.Create(), ApplicationStage.Applied, now, note: null);
        return application;
    }

    private string GetApplicantName()
    {
        var fullName = $"{CurrentUser.Name} {CurrentUser.SurName}".Trim();
        return string.IsNullOrWhiteSpace(fullName) ? CurrentUser.UserName ?? CurrentUser.GetId().ToString() : fullName;
    }

    private async Task<JobApplication> GetOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _jobApplicationRepository.FindOwnedAsync(id, CurrentUser.GetId(), cancellationToken: cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.JobApplication.NotFound);
    }

    private async Task EnsureJobIsOwnedAsync(Guid? jobId, Guid userId, CancellationToken cancellationToken)
    {
        if (jobId.HasValue && await _jobRepository.FindPersonalAsync(jobId.Value, userId, cancellationToken) is null)
        {
            throw new BusinessException(ExceptionCodes.JobApplication.JobNotFound);
        }
    }
}
