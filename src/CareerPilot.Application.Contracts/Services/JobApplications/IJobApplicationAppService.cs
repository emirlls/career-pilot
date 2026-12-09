using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.JobApplications;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.JobApplications;

public interface IJobApplicationAppService : IApplicationService
{
    Task<PagedResultDto<JobApplicationDto>> GetListAsync(JobApplicationListInput input, CancellationToken cancellationToken = default);

    Task<JobApplicationDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<JobApplicationDto> CreateAsync(JobApplicationSaveDto input, CancellationToken cancellationToken = default);

    Task<JobApplicationDto> UpdateAsync(Guid id, JobApplicationSaveDto input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Moves the application to another stage. Applications are never deleted: the company keeps the applicant in the
    /// posting's pipeline, so the user withdraws an application by moving it to the withdrawn stage.
    /// </summary>
    Task<JobApplicationDto> ChangeStageAsync(Guid id, JobApplicationStageChangeDto input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Applies to a company's published posting: a copy of the chosen resume goes to the company, which finds the
    /// applicant in the posting's pipeline, and the user gets an application record to follow it.
    /// </summary>
    Task<JobApplicationDto> ApplyAsync(Guid jobId, JobApplyDto input, CancellationToken cancellationToken = default);

    /// <summary>The user's application to the given job; <c>null</c> when there is none.</summary>
    Task<JobApplicationDto?> FindByJobAsync(Guid jobId, CancellationToken cancellationToken = default);
}
