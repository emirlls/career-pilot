using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Entities.Jobs;
using CareerPilot.Managers.Companies;
using CareerPilot.Managers.Jobs;
using CareerPilot.Permissions.Jobs;
using CareerPilot.Profiles.Jobs;
using CareerPilot.Repositories.Jobs;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Users;

namespace CareerPilot.Services.Jobs;

/// <summary>
/// Personal jobs are saved by an individual user outside any company; company jobs belong to the current tenant
/// and go through draft, published and closed. Every company call needs an active membership of the selected company.
/// </summary>
[Authorize]
public class JobAppService : CareerPilotAppService, IJobAppService
{
    private readonly IJobRepository _jobRepository;
    private readonly JobMapper _jobMapper;
    private readonly JobManager _jobManager;
    private readonly CompanyAccessManager _companyAccessManager;

    public JobAppService(
        IJobRepository jobRepository,
        JobMapper jobMapper,
        JobManager jobManager,
        CompanyAccessManager companyAccessManager
    )
    {
        _jobRepository = jobRepository;
        _jobMapper = jobMapper;
        _jobManager = jobManager;
        _companyAccessManager = companyAccessManager;
    }

    [Authorize(JobPermissions.Default)]
    public async Task<PagedResultDto<JobDto>> GetPersonalListAsync(JobListInput input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var totalCount = await _jobRepository.GetPersonalCountAsync(userId, cancellationToken);
        var jobs = await _jobRepository.GetPersonalListAsync(userId, input.SkipCount, input.MaxResultCount, cancellationToken);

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
        await _jobRepository.InsertAsync(job, autoSave: true, cancellationToken);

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
        await _jobManager.DeleteAsync(job, cancellationToken);
    }

    [Authorize(JobPermissions.Default)]
    public async Task<PagedResultDto<JobDto>> GetPublishedListAsync(JobListInput input, CancellationToken cancellationToken = default)
    {
        var now = Clock.Now;
        var totalCount = await _jobRepository.GetPublishedCountAcrossTenantsAsync(now, cancellationToken);
        var jobs = await _jobRepository.GetPublishedListAcrossTenantsAsync(now, input.SkipCount, input.MaxResultCount, cancellationToken);

        return ToPagedResult(totalCount, jobs);
    }

    [Authorize(JobPermissions.Default)]
    public async Task<JobDto> GetPublishedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = await _jobRepository.FindPublishedAcrossTenantsAsync(id, Clock.Now, cancellationToken)
                  ?? throw new BusinessException(ExceptionCodes.Job.NotFound);

        return _jobMapper.ToDto(job);
    }

    [Authorize(JobPermissions.Default)]
    public async Task<PagedResultDto<JobDto>> GetCompanyListAsync(JobListInput input, CancellationToken cancellationToken = default)
    {
        await EnsureCompanyMemberAsync(cancellationToken);
        var totalCount = await _jobRepository.GetCompanyCountAsync(cancellationToken);
        var jobs = await _jobRepository.GetCompanyListAsync(input.SkipCount, input.MaxResultCount, cancellationToken);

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
        var job = CreateJob(await EnsureCompanyMemberAsync(cancellationToken), ownerUserId: null, input);
        await _jobRepository.InsertAsync(job, autoSave: true, cancellationToken);

        return _jobMapper.ToDto(job);
    }

    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> CopyPersonalToCompanyAsync(Guid personalJobId, CancellationToken cancellationToken = default)
    {
        var tenantId = await EnsureCompanyMemberAsync(cancellationToken);

        // Saved jobs belong to the personal workspace (no tenant), which the company context filters out.
        Job personal;
        using (CurrentTenant.Change(null))
        {
            personal = await GetPersonalJobAsync(personalJobId, cancellationToken);
        }

        var draft = personal.CopyToCompany(GuidGenerator.Create(), tenantId, CurrentTenant.Name);
        await _jobRepository.InsertAsync(draft, autoSave: true, cancellationToken);

        return _jobMapper.ToDto(draft);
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
        await _jobRepository.UpdateAsync(job, autoSave: true, cancellationToken);

        return _jobMapper.ToDto(job);
    }

    [Authorize(JobPermissions.ManageCompany)]
    public async Task<JobDto> CloseCompanyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = await GetCompanyJobAsync(id, cancellationToken);
        job.Close();
        await _jobRepository.UpdateAsync(job, autoSave: true, cancellationToken);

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
            input.SourceUrl,
            Clock.Now
        );
        await _jobRepository.UpdateAsync(job, autoSave: true, cancellationToken);

        return _jobMapper.ToDto(job);
    }

    private async Task<Job> GetPersonalJobAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _jobRepository.FindPersonalAsync(id, CurrentUser.GetId(), cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
    }

    private async Task<Job> GetCompanyJobAsync(Guid id, CancellationToken cancellationToken)
    {
        await EnsureCompanyMemberAsync(cancellationToken);
        return await _jobRepository.FindCompanyAsync(id, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
    }

    /// <returns>The current company tenant.</returns>
    private async Task<Guid> EnsureCompanyMemberAsync(CancellationToken cancellationToken)
    {
        if (CurrentTenant.Id is null)
        {
            throw new BusinessException(ExceptionCodes.Job.TenantRequired);
        }

        return await _companyAccessManager.EnsureActiveMemberAsync(CurrentUser.GetId(), cancellationToken);
    }

    private PagedResultDto<JobDto> ToPagedResult(long totalCount, List<Job> jobs)
    {
        return new PagedResultDto<JobDto>(totalCount, jobs.Select(_jobMapper.ToDto).ToList());
    }
}
