using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Dtos.CareerAssistant;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.CareerAssistant;

public interface ICareerAssistantAppService : IApplicationService
{
    /// <summary>
    /// Queues a question answered from the user's approved resumes, saved jobs and notes. Poll the returned AI task;
    /// the completed task carries the answer with its citations.
    /// </summary>
    Task<AiTaskDto> AskAsync(CareerAssistantQuestionDto input, CancellationToken cancellationToken = default);
}
