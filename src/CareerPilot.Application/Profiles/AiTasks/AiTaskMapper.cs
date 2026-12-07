using CareerPilot.Dtos.AiTasks;
using CareerPilot.Entities.AiTasks;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.AiTasks;

public class AiTaskMapper : ITransientDependency
{
    public AiTaskDto ToDto(AiTask aiTask)
    {
        return new AiTaskDto(
            aiTask.Id,
            aiTask.Status,
            aiTask.Result,
            aiTask.ModelName,
            aiTask.FailureCode,
            aiTask.AttemptCount,
            aiTask.CreationTime,
            aiTask.StartedAt,
            aiTask.CompletedAt
        );
    }
}
