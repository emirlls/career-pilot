using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Dtos.CareerAssistant;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using CareerPilot.Managers.Consents;
using CareerPilot.Permissions.CareerAssistant;
using CareerPilot.Profiles.AiTasks;
using CareerPilot.Repositories.AiTasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Users;

namespace CareerPilot.Services.CareerAssistant;

[Authorize]
public class CareerAssistantAppService : CareerPilotAppService, ICareerAssistantAppService
{
    private readonly IAiTaskRepository _iAiTaskRepository;
    private readonly ConsentManager _consentManager;
    private readonly AiTaskMapper _aiTaskMapper;

    public CareerAssistantAppService(IAiTaskRepository aiTaskRepository, ConsentManager consentManager, AiTaskMapper aiTaskMapper)
    {
        _iAiTaskRepository = aiTaskRepository;
        _consentManager = consentManager;
        _aiTaskMapper = aiTaskMapper;
    }

    [Authorize(CareerAssistantPermissions.Ask)]
    public async Task<AiTaskDto> AskAsync(CareerAssistantQuestionDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await _consentManager.EnsureGrantedAsync(userId, ConsentType.AiProcessing, cancellationToken);

        var aiTask = new AiTask(
            GuidGenerator.Create(),
            userId,
            CurrentTenant.Id,
            AiTaskKind.CareerAssistant,
            SerializeInput(input),
            Clock.Now
        );
        await _iAiTaskRepository.InsertAsync(aiTask, autoSave: true, cancellationToken);

        return _aiTaskMapper.ToDto(aiTask);
    }

    /// <summary>The question and the latest turns; the oldest turns are dropped while the stored input is too long.</summary>
    private static string SerializeInput(CareerAssistantQuestionDto input)
    {
        var history = (input.History ?? [])
            .TakeLast(CareerAssistantConstants.MaxHistoryMessages)
            .Select(message => new ChatCompletionMessage(message.Role, message.Content.Trim()))
            .ToList();

        while (true)
        {
            var json = JsonSerializer.Serialize(new CareerAssistantTaskInput(input.Question.Trim(), history), JsonSerializerOptionsProvider.Web);
            if (json.Length <= AiTaskConstants.InputJsonMaxLength || history.Count == 0)
            {
                return json;
            }

            history.RemoveAt(0);
        }
    }
}
