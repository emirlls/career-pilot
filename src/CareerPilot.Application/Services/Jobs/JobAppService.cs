using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Entities.Jobs;
using CareerPilot.Managers.Matching;
using CareerPilot.Permissions.Jobs;
using CareerPilot.Profiles.Jobs;
using CareerPilot.Repositories.CareerNotes;
using CareerPilot.Repositories.Interviews;
using CareerPilot.Repositories.Jobs;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Users;

namespace CareerPilot.Services.Jobs;

/// <summary>
/// Personal jobs are saved by an individual user outside any company; company jobs belong to the current tenant
/// and go through draft, published and closed.
/// </summary>
[Authorize]
public class JobAppService : CareerPilotAppService, IJobAppService
{
    private readonly IJobRepository _iJobRepository;
    private readonly JobMapper _jobMapper;
    private readonly JobMatchManager _jobMatchManager;
    private readonly ICareerNoteRepository _iCareerNoteRepository;
    private readonly IInterviewPracticeRepository _iInterviewPracticeRepository;

    public JobAppService(
        IJobRepository jobRepository,
        JobMapper jobMapper,
        JobMatchManager jobMatchManager,
        ICareerNoteRepository careerNoteRepository,
        IInterviewPracticeRepository interviewPracticeRepository
    )
    {
        _iJobRepository = jobRepository;
        _jobMapper = jobMapper;
        _jobMatchManager = jobMatchManager;
        _iCareerNoteRepository = careerNoteRepository;
        _iInterviewPracticeRepository = interviewPracticeRepository;
    }

    [Authorize(JobPermissions.Default)]
    public async Task<PagedResultDto<JobDto>> GetPersonalListAsync(JobListInput input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var totalCount = await _iJobRepository.GetPersonalCountAsync(userId, cancellationToken);
        var jobs = await _iJobRepository.GetPersonalListAsync(userId, input.SkipCount, input.MaxResultCount, cancellationToken);

        return ToPagedResult(totalCount, jobs);
    }

    [Authorize(JobPermissions.Default)]
    public async Task<JobDto> GetPersonalAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _jobMapper.ToDto(await GetPersonalJobAsync(id, cancellationToken));
    }

    [Authorize(JobPermissions.ManagePersonal)]
    public async Task<JobDto> CreatePersonalAsync(JobSaveDto input, CancellationToken cancellationToken = default)
    {
        var job = CreateJob(tenantId: null, CurrentUser.GetId(), input);
        await _iJobRepository.InsertAsync(job, autoSave: true, cancellationToken);

        return _jobMapper.ToDto(job);
    }

    [Authorize(JobPermissions.ManagePersonal)]
    public async Task<JobDto> UpdatePersonalAsync(Guid id, JobSaveDto input, CancellationToken cancellationToken = default)
    {
        var job = await GetPersonalJobAsync(id, cancellationToken);
        return await UpdateJobAsync(job, input, cancellationToken);
    }

    [Authorize(JobPermissions.ManagePersonal)]
    public async Task DeletePersonalAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = await GetPersonalJobAsync(id, cancellationToken);

        // The job is soft deleted, but its matches quote the user's resume and go for good, with its vectors.
        await _jobMatchManager.DeleteForJobAsync(job.Id, cancellationToken);

        // Notes and interview practices are the user's own work: they stay, without the link to the job.
        await _iCareerNoteRepository.DetachJobAsync(job.Id, cancellationToken);
        await _iInterviewPracticeRepository.DetachJobAsync(job.Id, cancellationToken);
        await _iJobRepository.DeleteAsync(job, autoSave: true, cancellationToken);
    }

    [Authorize(JobPermissions.Default)]
    public async Task<PagedResultDto<JobDto>> GetCompanyListAsync(JobListInput input, CancellationToken cancellationToken = default)
    {
        EnsureCompanyContext();
        var totalCount = await _iJobRepository.GetCompanyCountAsync(cancellationToken);
        var jobs = await _iJobRepository.GetCompanyListAsync(input.SkipCount, input.MaxResultCount, cancellationToken);

        return ToPagedResult(totalCount, jobs);
    }

    [Authorize(JobPermissions.Default)]
    public async Task<JobDto> GetCompanyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _jobMapper.ToDto(await GetCompanyJobAsync(id, cancellationToken));
    }

    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> CreateCompanyAsync(JobSaveDto input, CancellationToken cancellationToken = default)
    {
        var job = CreateJob(EnsureCompanyContext(), ownerUserId: null, input);
        await _iJobRepository.InsertAsync(job, autoSave: true, cancellationToken);

        return _jobMapper.ToDto(job);
    }

    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> UpdateCompanyAsync(Guid id, JobSaveDto input, CancellationToken cancellationToken = default)
    {
        var job = await GetCompanyJobAsync(id, cancellationToken);
        return await UpdateJobAsync(job, input, cancellationToken);
    }

    [Authorize(JobPermissions.PublishCompany)]
    public async Task<JobDto> PublishCompanyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = await GetCompanyJobAsync(id, cancellationToken);
        job.Publish(Clock.Now);
        await _iJobRepository.UpdateAsync(job, autoSave: true, cancellationToken);

        return _jobMapper.ToDto(job);
    }

    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> CloseCompanyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = await GetCompanyJobAsync(id, cancellationToken);
        job.Close();
        await _iJobRepository.UpdateAsync(job, autoSave: true, cancellationToken);

        return _jobMapper.ToDto(job);
    }

    private Job CreateJob(Guid? tenantId, Guid? ownerUserId, JobSaveDto input)
    {
        return new Job(
            GuidGenerator.Create(),
            tenantId,
            ownerUserId,
            input.Title,
            input.CompanyName,
            input.Description,
            _jobMapper.SerializeList(input.RequiredSkills),
            _jobMapper.SerializeList(input.PreferredSkills),
            _jobMapper.SerializeList(input.LanguageRequirements),
            input.MinimumExperienceYears,
            input.MaximumExperienceYears,
            input.Location,
            input.WorkMode,
            input.EmploymentType,
            input.ClosingAt,
            input.SourceUrl
        );
    }

    private async Task<JobDto> UpdateJobAsync(Job job, JobSaveDto input, CancellationToken cancellationToken)
    {
        job.Update(
            input.Title,
            input.CompanyName,
            input.Description,
            _jobMapper.SerializeList(input.RequiredSkills),
            _jobMapper.SerializeList(input.PreferredSkills),
            _jobMapper.SerializeList(input.LanguageRequirements),
            input.MinimumExperienceYears,
            input.MaximumExperienceYears,
            input.Location,
            input.WorkMode,
            input.EmploymentType,
            input.ClosingAt,
            input.SourceUrl
        );
        await _iJobRepository.UpdateAsync(job, autoSave: true, cancellationToken);

        return _jobMapper.ToDto(job);
    }

    private async Task<Job> GetPersonalJobAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _iJobRepository.FindPersonalAsync(id, CurrentUser.GetId(), cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
    }

    private async Task<Job> GetCompanyJobAsync(Guid id, CancellationToken cancellationToken)
    {
        EnsureCompanyContext();
        return await _iJobRepository.FindCompanyAsync(id, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
    }

    private Guid EnsureCompanyContext()
    {
        return CurrentTenant.Id ?? throw new BusinessException(ExceptionCodes.Job.TenantRequired);
    }

    private PagedResultDto<JobDto> ToPagedResult(long totalCount, List<Job> jobs)
    {
        return new PagedResultDto<JobDto>(totalCount, jobs.Select(_jobMapper.ToDto).ToList());
    }
}
