using CareerPilot.Applications;
using CareerPilot.Constants;
using CareerPilot.Dtos.Applications;
using CareerPilot.Entities.Applications;
using CareerPilot.Repositories.Applications;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Services.Applications;
using Volo.Abp;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Users;

namespace CareerPilot.Services.Applications;

public class JobApplicationAppService : CareerPilotAppService, IJobApplicationAppService
{
    private const int MaximumPageSize = 100;
    private readonly IJobApplicationRepository jobApplicationRepository;
    private readonly IJobRepository jobRepository;
    private readonly JobApplicationMapper jobApplicationMapper;
    private readonly ICurrentTenant currentTenant;

    public JobApplicationAppService(IJobApplicationRepository jobApplicationRepository,
        IJobRepository jobRepository, JobApplicationMapper jobApplicationMapper, ICurrentTenant currentTenant)
    {
        this.jobApplicationRepository = jobApplicationRepository;
        this.jobRepository = jobRepository;
        this.jobApplicationMapper = jobApplicationMapper;
        this.currentTenant = currentTenant;
    }

    public async Task<List<JobApplicationDto>> GetMineAsync(int skipCount = 0, int maxResultCount = 50,
        CancellationToken cancellationToken = default)
    {
        ValidatePage(skipCount, maxResultCount);
        var applications = await jobApplicationRepository.GetOwnedListAsync(
            CurrentUser.GetId(), skipCount, maxResultCount, cancellationToken);
        return applications.Select(jobApplicationMapper.ToDto).ToList();
    }

    public async Task<JobApplicationDto> CreateAsync(UpsertJobApplicationDto input,
        CancellationToken cancellationToken = default)
    {
        Validate(input);
        await ValidateOwnedJobAsync(input.JobId, cancellationToken);
        var application = new JobApplication(GuidGenerator.Create(), GuidGenerator.Create(), CurrentUser.GetId(), input.JobId,
            input.Position, input.CompanyName, input.Source, input.JobUrl, input.Notes,
            input.AppliedAt, input.FollowUpAt, Clock.Now);
        using (currentTenant.Change(null))
            await jobApplicationRepository.InsertAsync(application, autoSave: true, cancellationToken);
        return jobApplicationMapper.ToDto(application);
    }

    public async Task<JobApplicationDto> UpdateAsync(Guid applicationId, UpsertJobApplicationDto input,
        CancellationToken cancellationToken = default)
    {
        Validate(input);
        var application = await FindOwnedAsync(applicationId, cancellationToken);
        if (input.JobId.HasValue && input.JobId != application.JobId)
            throw new BusinessException(ExceptionCodes.JobApplication.InvalidInput);
        application.UpdateDetails(input.Position, input.CompanyName, input.Source, input.JobUrl,
            input.Notes, input.AppliedAt, input.FollowUpAt);
        using (currentTenant.Change(null))
            await jobApplicationRepository.UpdateAsync(application, autoSave: true, cancellationToken);
        return jobApplicationMapper.ToDto(application);
    }

    public async Task<JobApplicationDto> ChangeStageAsync(Guid applicationId, ChangeApplicationStageDto input,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(input.Stage) || input.Note?.Length > ApplicationConstants.MaxNotesLength)
            throw new BusinessException(ExceptionCodes.JobApplication.InvalidStage);
        var application = await FindOwnedAsync(applicationId, cancellationToken);
        application.ChangeStage(GuidGenerator.Create(), input.Stage, Clock.Now, input.Note);
        using (currentTenant.Change(null))
            await jobApplicationRepository.UpdateAsync(application, autoSave: true, cancellationToken);
        return jobApplicationMapper.ToDto(application);
    }

    private async Task ValidateOwnedJobAsync(Guid? jobId, CancellationToken cancellationToken)
    {
        if (jobId.HasValue && await jobRepository.FindPersonalJobAsync(
                jobId.Value, CurrentUser.GetId(), cancellationToken) is null)
            throw new BusinessException(ExceptionCodes.JobApplication.JobNotFound);
    }

    private async Task<JobApplication> FindOwnedAsync(Guid applicationId, CancellationToken cancellationToken) =>
        await jobApplicationRepository.FindOwnedAsync(applicationId, CurrentUser.GetId(), cancellationToken)
        ?? throw new BusinessException(ExceptionCodes.JobApplication.NotFound);

    private static void Validate(UpsertJobApplicationDto input)
    {
        if (input is null || input.Position?.Length > ApplicationConstants.MaxPositionLength ||
            input.CompanyName?.Length > ApplicationConstants.MaxCompanyLength ||
            input.Source?.Length > ApplicationConstants.MaxSourceLength ||
            input.JobUrl?.Length > ApplicationConstants.MaxUrlLength ||
            input.Notes?.Length > ApplicationConstants.MaxNotesLength ||
            input.AppliedAt > DateTime.UtcNow.AddYears(1) || input.FollowUpAt < DateTime.UtcNow.AddYears(-10))
            throw new BusinessException(ExceptionCodes.JobApplication.InvalidInput);
    }

    private static void ValidatePage(int skipCount, int maxResultCount)
    {
        if (skipCount < 0 || maxResultCount is < 1 or > MaximumPageSize)
            throw new BusinessException(ExceptionCodes.JobApplication.InvalidInput);
    }
}
