using System.Text.Json;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Dtos.CareerAssistant;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.AiTasks;

public class AiTaskMapper : ITransientDependency
{
    public AiTaskDto ToDto(AiTask aiTask)
    {
        return new AiTaskDto(
            aiTask.Id,
            aiTask.Kind,
            aiTask.JobId,
            aiTask.Status,
            aiTask.Result,
            ReadJobRequirements(aiTask),
            ReadCompletedResult<CareerAssistantAnswerDto>(aiTask, AiTaskKind.CareerAssistant),
            aiTask.ModelName,
            aiTask.FailureCode,
            aiTask.AttemptCount,
            aiTask.CreationTime,
            aiTask.StartedAt,
            aiTask.CompletedAt
        );
    }

    private static JobRequirementsDto? ReadJobRequirements(AiTask aiTask)
    {
        return ReadCompletedResult<JobRequirementsDto>(aiTask, AiTaskKind.JobRequirements);
    }

    private static T? ReadCompletedResult<T>(AiTask aiTask, AiTaskKind kind) where T : class
    {
        if (aiTask.Kind != kind || aiTask.Status != AiTaskStatus.Completed || aiTask.Result is null)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(aiTask.Result, JsonSerializerOptionsProvider.Web);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
