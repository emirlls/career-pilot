using System.Text.Json;
using System.Text.Json.Serialization;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Repositories.AiTasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace CareerPilot.AI;

public sealed class AiTaskProcessor : IAiTaskProcessor, ITransientDependency
{
    private static readonly JsonSerializerOptions InputJsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly IAiTaskRepository aiTaskRepository;
    private readonly ILocalAiChatClient localAiChatClient;
    private readonly ICurrentTenant currentTenant;
    private readonly IDataFilter<IMultiTenant> multiTenantFilter;
    private readonly IUnitOfWorkManager unitOfWorkManager;
    private readonly IClock clock;

    public AiTaskProcessor(
        IAiTaskRepository aiTaskRepository,
        ILocalAiChatClient localAiChatClient,
        ICurrentTenant currentTenant,
        IDataFilter<IMultiTenant> multiTenantFilter,
        IUnitOfWorkManager unitOfWorkManager,
        IClock clock)
    {
        this.aiTaskRepository = aiTaskRepository;
        this.localAiChatClient = localAiChatClient;
        this.currentTenant = currentTenant;
        this.multiTenantFilter = multiTenantFilter;
        this.unitOfWorkManager = unitOfWorkManager;
        this.clock = clock;
    }

    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        var aiTask = await ClaimNextAsync(cancellationToken);
        if (aiTask is null)
        {
            return false;
        }

        var result = await RunInferenceAsync(aiTask, cancellationToken);
        if (result.Succeeded)
        {
            aiTask.Complete(result.Content!, result.ModelName!, clock.Now);
        }
        else
        {
            var failureCode = result.InvalidResponse
                ? ExceptionCodes.LocalAiService.InvalidResponse
                : ExceptionCodes.LocalAiService.Unavailable;
            aiTask.Fail(failureCode, clock.Now);
        }

        await SaveTaskAsync(aiTask, cancellationToken);
        return true;
    }

    private async Task<AiTask?> ClaimNextAsync(CancellationToken cancellationToken)
    {
        using (currentTenant.Change(null))
        using (multiTenantFilter.Disable())
        using (var unitOfWork = unitOfWorkManager.Begin(requiresNew: true, isTransactional: false))
        {
            var task = await aiTaskRepository.FindNextPendingOrStaleAsync(
                clock.Now.AddMinutes(-30), cancellationToken);
            if (task is null)
            {
                await unitOfWork.CompleteAsync(cancellationToken);
                return null;
            }

            task.Start(clock.Now);
            await aiTaskRepository.UpdateAsync(task, autoSave: true, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return task;
        }
    }

    private async Task<LocalAiChatResult> RunInferenceAsync(AiTask task, CancellationToken cancellationToken)
    {
        CreateAiChatTaskDto? input;
        try
        {
            input = JsonSerializer.Deserialize<CreateAiChatTaskDto>(task.InputJson, InputJsonOptions);
        }
        catch (JsonException)
        {
            return new LocalAiChatResult(false, true, null, null);
        }

        if (input is null)
        {
            return new LocalAiChatResult(false, true, null, null);
        }

        return await localAiChatClient.ChatAsync(input, cancellationToken);
    }

    private async Task SaveTaskAsync(AiTask task, CancellationToken cancellationToken)
    {
        using (currentTenant.Change(task.TenantId))
        using (var unitOfWork = unitOfWorkManager.Begin(requiresNew: true, isTransactional: false))
        {
            await aiTaskRepository.UpdateAsync(task, autoSave: true, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
        }
    }
}
