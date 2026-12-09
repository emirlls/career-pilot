using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.JobMatches;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.JobMatches;

/// <summary>
/// Compares the user's resume (its approved parse) with one of the user's saved jobs. The match is queued; poll
/// <see cref="GetAsync"/> until it is completed.
/// </summary>
public interface IJobMatchAppService : IApplicationService
{
    Task<JobMatchDto> CreatePersonalAsync(Guid jobId, JobMatchCreateDto input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Matches the resume with a company's published job. The match belongs to the user; while the resume analysis
    /// and the job's requirements stay the same, the earlier match is returned instead of a new one.
    /// </summary>
    Task<JobMatchDto> CreatePublishedAsync(Guid jobId, JobMatchCreateDto input, CancellationToken cancellationToken = default);

    Task<JobMatchDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResultDto<JobMatchDto>> GetListAsync(JobMatchListInput input, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
