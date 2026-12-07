using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.JobApplications;
using CareerPilot.Entities.JobApplications;
using CareerPilot.Permissions.JobApplications;
using CareerPilot.Profiles.JobApplications;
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
    private readonly IJobApplicationRepository _iJobApplicationRepository;
    private readonly IJobRepository _iJobRepository;
    private readonly JobApplicationMapper _jobApplicationMapper;

    public JobApplicationAppService(
        IJobApplicationRepository jobApplicationRepository,
        IJobRepository jobRepository,
        JobApplicationMapper jobApplicationMapper
    )
    {
        _iJobApplicationRepository = jobApplicationRepository;
        _iJobRepository = jobRepository;
        _jobApplicationMapper = jobApplicationMapper;
    }

    [Authorize(JobApplicationPermissions.Default)]
    public async Task<PagedResultDto<JobApplicationDto>> GetListAsync(
        JobApplicationListInput input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var totalCount = await _iJobApplicationRepository.GetOwnedCountAsync(userId, cancellationToken);
        var applications = await _iJobApplicationRepository.GetOwnedListAsync(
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
        await _iJobApplicationRepository.InsertAsync(application, autoSave: true, cancellationToken);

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
        await _iJobApplicationRepository.UpdateAsync(application, autoSave: true, cancellationToken);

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
        await _iJobApplicationRepository.UpdateAsync(application, autoSave: true, cancellationToken);

        return _jobApplicationMapper.ToDto(application);
    }

    [Authorize(JobApplicationPermissions.Manage)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var application = await GetOwnedAsync(id, cancellationToken);
        await _iJobApplicationRepository.DeleteAsync(application, autoSave: true, cancellationToken);
    }

    private async Task<JobApplication> GetOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _iJobApplicationRepository.FindOwnedAsync(id, CurrentUser.GetId(), cancellationToken: cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.JobApplication.NotFound);
    }

    private async Task EnsureJobIsOwnedAsync(Guid? jobId, Guid userId, CancellationToken cancellationToken)
    {
        if (jobId.HasValue && await _iJobRepository.FindPersonalAsync(jobId.Value, userId, cancellationToken) is null)
        {
            throw new BusinessException(ExceptionCodes.JobApplication.JobNotFound);
        }
    }
}
