using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using CareerPilot.Managers.Consents;
using CareerPilot.Permissions.AiTasks;
using CareerPilot.Profiles.AiTasks;
using CareerPilot.Repositories.AiTasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Users;

namespace CareerPilot.Services.AiTasks;

[Authorize]
public class AiTaskAppService : CareerPilotAppService, IAiTaskAppService
{
    private readonly IAiTaskRepository _iAiTaskRepository;
    private readonly ConsentManager _consentManager;
    private readonly AiTaskMapper _aiTaskMapper;

    public AiTaskAppService(IAiTaskRepository aiTaskRepository, ConsentManager consentManager, AiTaskMapper aiTaskMapper)
    {
        _iAiTaskRepository = aiTaskRepository;
        _consentManager = consentManager;
        _aiTaskMapper = aiTaskMapper;
    }

    [Authorize(AiTaskPermissions.Submit)]
    public async Task<AiTaskDto> CreateChatAsync(AiChatTaskCreateDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await _consentManager.EnsureGrantedAsync(userId, ConsentType.AiProcessing, cancellationToken);

        var request = new ChatCompletionRequest(
            input.Messages.Select(message => new ChatCompletionMessage(message.Role, message.Content)).ToList(),
            input.Temperature ?? AiTaskConstants.DefaultTemperature
        );
        var aiTask = new AiTask(
            GuidGenerator.Create(),
            userId,
            CurrentTenant.Id,
            AiTaskKind.Chat,
            JsonSerializer.Serialize(request, JsonSerializerOptionsProvider.Web),
            Clock.Now
        );

        await _iAiTaskRepository.InsertAsync(aiTask, autoSave: true, cancellationToken);
        return _aiTaskMapper.ToDto(aiTask);
    }

    [Authorize(AiTaskPermissions.Default)]
    public async Task<AiTaskDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var aiTask = await _iAiTaskRepository.FindOwnedAsync(id, CurrentUser.GetId(), cancellationToken)
                     ?? throw new BusinessException(ExceptionCodes.AiTask.NotFound);

        return _aiTaskMapper.ToDto(aiTask);
    }

    [Authorize(AiTaskPermissions.Default)]
    public async Task<PagedResultDto<AiTaskDto>> GetListAsync(AiTaskListInput input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var totalCount = await _iAiTaskRepository.GetOwnedCountAsync(userId, cancellationToken);
        var aiTasks = await _iAiTaskRepository.GetOwnedListAsync(userId, input.SkipCount, input.MaxResultCount, cancellationToken);

        return new PagedResultDto<AiTaskDto>(totalCount, aiTasks.Select(_aiTaskMapper.ToDto).ToList());
    }
}
