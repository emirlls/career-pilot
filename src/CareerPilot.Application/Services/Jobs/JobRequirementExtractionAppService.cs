using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Entities.Jobs;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using CareerPilot.Managers.Consents;
using CareerPilot.Permissions.Jobs;
using CareerPilot.Profiles.AiTasks;
using CareerPilot.Repositories.AiTasks;
using CareerPilot.Repositories.Jobs;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Users;

namespace CareerPilot.Services.Jobs;

[Authorize]
public class JobRequirementExtractionAppService : CareerPilotAppService, IJobRequirementExtractionAppService
{
    private readonly IJobRepository _iJobRepository;
    private readonly IAiTaskRepository _iAiTaskRepository;
    private readonly ConsentManager _consentManager;
    private readonly AiTaskMapper _aiTaskMapper;

    public JobRequirementExtractionAppService(
        IJobRepository jobRepository,
        IAiTaskRepository aiTaskRepository,
        ConsentManager consentManager,
        AiTaskMapper aiTaskMapper
    )
    {
        _iJobRepository = jobRepository;
        _iAiTaskRepository = aiTaskRepository;
        _consentManager = consentManager;
        _aiTaskMapper = aiTaskMapper;
    }

    [Authorize(JobPermissions.ManagePersonal)]
    public async Task<AiTaskDto> ExtractPersonalAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        var job = await _iJobRepository.FindPersonalAsync(jobId, CurrentUser.GetId(), cancellationToken)
                  ?? throw new BusinessException(ExceptionCodes.Job.NotFound);

        return await QueueAsync(job, cancellationToken);
    }

    [Authorize(JobPermissions.ManageCompany)]
    public async Task<AiTaskDto> ExtractCompanyAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        if (CurrentTenant.Id is null)
        {
            throw new BusinessException(ExceptionCodes.Job.TenantRequired);
        }

        var job = await _iJobRepository.FindCompanyAsync(jobId, cancellationToken)
                  ?? throw new BusinessException(ExceptionCodes.Job.NotFound);

        return await QueueAsync(job, cancellationToken);
    }

    private async Task<AiTaskDto> QueueAsync(Job job, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId();
        await _consentManager.EnsureGrantedAsync(userId, ConsentType.AiProcessing, cancellationToken);

        // The posting is copied into the task: later edits of the job do not change what the model reads.
        var request = new JobRequirementExtractionRequest(job.Title, job.Description);
        var aiTask = new AiTask(
            GuidGenerator.Create(),
            userId,
            job.TenantId,
            AiTaskKind.JobRequirements,
            JsonSerializer.Serialize(request, JsonSerializerOptionsProvider.Web),
            Clock.Now,
            job.Id
        );

        await _iAiTaskRepository.InsertAsync(aiTask, autoSave: true, cancellationToken);
        return _aiTaskMapper.ToDto(aiTask);
    }
}
