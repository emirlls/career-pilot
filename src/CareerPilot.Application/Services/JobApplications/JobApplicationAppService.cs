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
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IJobRepository _jobRepository;
    private readonly JobApplicationMapper _jobApplicationMapper;

    public JobApplicationAppService(
        IJobApplicationRepository jobApplicationRepository,
        IJobRepository jobRepository,
        JobApplicationMapper jobApplicationMapper
    )
    {
        _jobApplicationRepository = jobApplicationRepository;
        _jobRepository = jobRepository;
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
