using CareerPilot.Constants;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Entities.Jobs;
using CareerPilot.Enums.Jobs;
using CareerPilot.Jobs;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Services.Jobs;
using Volo.Abp;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Users;

namespace CareerPilot.Services.Jobs;

public class JobAppService : CareerPilotAppService, IJobAppService
{
    private const int MaximumPageSize = 100;
    private readonly IJobRepository jobRepository;
    private readonly JobMapper jobMapper;
    private readonly ICurrentTenant currentTenant;

    public JobAppService(IJobRepository jobRepository, JobMapper jobMapper, ICurrentTenant currentTenant)
    {
        this.jobRepository = jobRepository;
        this.jobMapper = jobMapper;
        this.currentTenant = currentTenant;
    }

    public async Task<List<JobDto>> GetMineAsync(int skipCount = 0, int maxResultCount = 50, CancellationToken cancellationToken = default)
    {
        ValidatePage(skipCount, maxResultCount);
        var jobs = await jobRepository.GetPersonalJobsAsync(CurrentUser.GetId(), skipCount, maxResultCount, cancellationToken);
        return jobs.Select(jobMapper.ToDto).ToList();
    }

    public async Task<JobDto> CreateMineAsync(UpsertJobDto input, CancellationToken cancellationToken = default)
    {
        Validate(input);
        var job = CreateJob(null, CurrentUser.GetId(), input);
        using (currentTenant.Change(null))
            await jobRepository.InsertAsync(job, autoSave: true, cancellationToken);
        return jobMapper.ToDto(job);
    }

    public async Task<JobDto> UpdateMineAsync(Guid jobId, UpsertJobDto input, CancellationToken cancellationToken = default)
    {
        Validate(input);
        var job = await FindPersonalJobAsync(jobId, cancellationToken);
        Update(job, input);
        using (currentTenant.Change(null))
            await jobRepository.UpdateAsync(job, autoSave: true, cancellationToken);
        return jobMapper.ToDto(job);
    }

    public async Task DeleteMineAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        var job = await FindPersonalJobAsync(jobId, cancellationToken);
        using (currentTenant.Change(null))
            await jobRepository.DeleteAsync(job, autoSave: true, cancellationToken);
    }

    public async Task<List<JobDto>> GetCompanyJobsAsync(int skipCount = 0, int maxResultCount = 50, CancellationToken cancellationToken = default)
    {
        ValidatePage(skipCount, maxResultCount);
        var tenantId = RequireTenant();
        var jobs = await jobRepository.GetCompanyJobsAsync(tenantId, skipCount, maxResultCount, cancellationToken);
        return jobs.Select(jobMapper.ToDto).ToList();
    }

    public async Task<JobDto> CreateCompanyJobAsync(UpsertJobDto input, CancellationToken cancellationToken = default)
    {
        Validate(input);
        var job = CreateJob(RequireTenant(), null, input);
        await jobRepository.InsertAsync(job, autoSave: true, cancellationToken);
        return jobMapper.ToDto(job);
    }

    public async Task<JobDto> UpdateCompanyJobAsync(Guid jobId, UpsertJobDto input, CancellationToken cancellationToken = default)
    {
        Validate(input);
        var job = await FindCompanyJobAsync(jobId, cancellationToken);
        Update(job, input);
        await jobRepository.UpdateAsync(job, autoSave: true, cancellationToken);
        return jobMapper.ToDto(job);
    }

    public async Task<JobDto> PublishCompanyJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        var job = await FindCompanyJobAsync(jobId, cancellationToken);
        job.Publish(Clock.Now);
        await jobRepository.UpdateAsync(job, autoSave: true, cancellationToken);
        return jobMapper.ToDto(job);
    }

    public async Task<JobDto> CloseCompanyJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        var job = await FindCompanyJobAsync(jobId, cancellationToken);
        job.Close();
        await jobRepository.UpdateAsync(job, autoSave: true, cancellationToken);
        return jobMapper.ToDto(job);
    }

    private async Task<Job> FindPersonalJobAsync(Guid jobId, CancellationToken cancellationToken) =>
        await jobRepository.FindPersonalJobAsync(jobId, CurrentUser.GetId(), cancellationToken)
        ?? throw new BusinessException(ExceptionCodes.Job.NotFound);

    private async Task<Job> FindCompanyJobAsync(Guid jobId, CancellationToken cancellationToken) =>
        await jobRepository.FindCompanyJobAsync(jobId, RequireTenant(), cancellationToken)
        ?? throw new BusinessException(ExceptionCodes.Job.NotFound);

    private Guid RequireTenant() => currentTenant.Id ?? throw new BusinessException(ExceptionCodes.Job.TenantRequired);

    private Job CreateJob(Guid? tenantId, Guid? ownerUserId, UpsertJobDto input) =>
        new(GuidGenerator.Create(), tenantId, ownerUserId, input.Title, input.CompanyName,
            input.Description, jobMapper.Serialize(input.RequiredSkills, JobConstants.MaxSkillCount),
            jobMapper.Serialize(input.PreferredSkills, JobConstants.MaxSkillCount),
            jobMapper.Serialize(input.LanguageRequirements, JobConstants.MaxLanguageCount),
            input.MinimumExperienceYears, input.MaximumExperienceYears, input.Location,
            input.WorkMode, input.EmploymentType, input.ClosingAt, input.SourceUrl);

    private void Update(Job job, UpsertJobDto input) =>
        job.Update(input.Title, input.CompanyName, input.Description,
            jobMapper.Serialize(input.RequiredSkills, JobConstants.MaxSkillCount),
            jobMapper.Serialize(input.PreferredSkills, JobConstants.MaxSkillCount),
            jobMapper.Serialize(input.LanguageRequirements, JobConstants.MaxLanguageCount),
            input.MinimumExperienceYears, input.MaximumExperienceYears, input.Location,
            input.WorkMode, input.EmploymentType, input.ClosingAt, input.SourceUrl);

    private static void Validate(UpsertJobDto input)
    {
        if (input.RequiredSkills is null || input.PreferredSkills is null || input.LanguageRequirements is null ||
            input.RequiredSkills.Count > JobConstants.MaxSkillCount ||
            input.PreferredSkills.Count > JobConstants.MaxSkillCount ||
            input.LanguageRequirements.Count > JobConstants.MaxLanguageCount ||
            !Enum.IsDefined(input.WorkMode) || !Enum.IsDefined(input.EmploymentType) ||
            input.ClosingAt.HasValue && input.ClosingAt.Value <= DateTime.UtcNow)
            throw new BusinessException(ExceptionCodes.Job.InvalidInput);
    }

    private static void ValidatePage(int skipCount, int maxResultCount)
    {
        if (skipCount < 0 || maxResultCount is < 1 or > MaximumPageSize)
            throw new BusinessException(ExceptionCodes.Job.InvalidInput);
    }
}
