using System.Text.Json;
using CareerPilot.Dtos.AiTasks;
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
        if (aiTask.Kind != AiTaskKind.JobRequirements || aiTask.Status != AiTaskStatus.Completed || aiTask.Result is null)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<JobRequirementsDto>(aiTask.Result, JsonSerializerOptionsProvider.Web);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
