using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.AiTasks;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Jobs;

/// <summary>
/// Queues the local model to read a job posting's requirements. Poll the returned AI task; once it is completed
/// its <see cref="AiTaskDto.JobRequirements"/> is a draft the user edits and saves with the job update.
/// </summary>
public interface IJobRequirementExtractionAppService : IApplicationService
{
    Task<AiTaskDto> ExtractPersonalAsync(Guid jobId, CancellationToken cancellationToken = default);

    Task<AiTaskDto> ExtractCompanyAsync(Guid jobId, CancellationToken cancellationToken = default);
}
