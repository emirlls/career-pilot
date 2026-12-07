using System.Text.Json;
using System.Text.Json.Serialization;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Enums.AiTasks;
using CareerPilot.Repositories.AiTasks;
using Volo.Abp;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Users;

namespace CareerPilot.Services.AiTasks;

public class AiTaskAppService : CareerPilotAppService, IAiTaskAppService
{
    private const int MaxTotalContentLength = 24000;
    private static readonly JsonSerializerOptions InputJsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly IAiTaskRepository aiTaskRepository;
    private readonly ICurrentTenant currentTenant;

    public AiTaskAppService(
        IAiTaskRepository aiTaskRepository,
        ICurrentTenant currentTenant)
    {
        this.aiTaskRepository = aiTaskRepository;
        this.currentTenant = currentTenant;
    }

    public async Task<AiTaskDto> SubmitChatAsync(
        CreateAiChatTaskDto input,
        CancellationToken cancellationToken = default)
    {
        ValidateInput(input);

        var task = new AiTask(
            GuidGenerator.Create(),
            CurrentUser.GetId(),
            currentTenant.Id,
            JsonSerializer.Serialize(input, InputJsonOptions));
        await aiTaskRepository.InsertAsync(task, autoSave: true, cancellationToken);
        return ToDto(task);
    }

    public async Task<AiTaskDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await aiTaskRepository.FindOwnedAsync(
            id,
            CurrentUser.GetId(),
            currentTenant.Id,
            cancellationToken);

        return task is null
            ? throw new BusinessException(ExceptionCodes.AiTask.NotFound)
            : ToDto(task);
    }

    private static void ValidateInput(CreateAiChatTaskDto input)
    {
        if (input is null || input.Messages is null)
        {
            throw new BusinessException(ExceptionCodes.AiTask.InvalidInput);
        }

        var isInvalid = input.Messages.Count is < 1 or > 32 ||
            input.Temperature is < 0 or > 1 ||
            !input.Messages.Any(message => message?.Role == AiChatRole.User) ||
            input.Messages.Any(message =>
                message is null ||
                !Enum.IsDefined(message.Role) ||
                string.IsNullOrWhiteSpace(message.Content) ||
                message.Content.Length > 12000) ||
            input.Messages.Where(message => message is not null)
                .Sum(message => message.Content?.Length ?? 0) > MaxTotalContentLength;

        if (isInvalid)
        {
            throw new BusinessException(ExceptionCodes.AiTask.InvalidInput);
        }
    }

    private static AiTaskDto ToDto(AiTask task) => new(
        task.Id,
        task.Status,
        task.Result,
        task.ModelName,
        task.FailureCode,
        task.CreationTime,
        task.StartedAt,
        task.CompletedAt);
}
