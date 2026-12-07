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

    Task<JobApplicationDto> ChangeStageAsync(Guid id, JobApplicationStageChangeDto input, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
