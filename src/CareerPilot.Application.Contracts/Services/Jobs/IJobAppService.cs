using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Jobs;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Jobs;

public interface IJobAppService : IApplicationService
{
    Task<PagedResultDto<JobDto>> GetPersonalListAsync(JobListInput input, CancellationToken cancellationToken = default);

    Task<JobDto> GetPersonalAsync(Guid id, CancellationToken cancellationToken = default);

    Task<JobDto> CreatePersonalAsync(JobSaveDto input, CancellationToken cancellationToken = default);

    Task<JobDto> UpdatePersonalAsync(Guid id, JobSaveDto input, CancellationToken cancellationToken = default);

    Task DeletePersonalAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Published company jobs of every company that are still open.</summary>
    Task<PagedResultDto<JobDto>> GetPublishedListAsync(JobListInput input, CancellationToken cancellationToken = default);

    Task<JobDto> GetPublishedAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResultDto<JobDto>> GetCompanyListAsync(JobListInput input, CancellationToken cancellationToken = default);

    Task<JobDto> GetCompanyAsync(Guid id, CancellationToken cancellationToken = default);

    Task<JobDto> CreateCompanyAsync(JobSaveDto input, CancellationToken cancellationToken = default);

    /// <summary>A draft of the current company with the content of one of the user's own saved jobs.</summary>
    Task<JobDto> CopyPersonalToCompanyAsync(Guid personalJobId, CancellationToken cancellationToken = default);

    Task<JobDto> UpdateCompanyAsync(Guid id, JobSaveDto input, CancellationToken cancellationToken = default);

    Task<JobDto> PublishCompanyAsync(Guid id, CancellationToken cancellationToken = default);

    Task<JobDto> CloseCompanyAsync(Guid id, CancellationToken cancellationToken = default);
}
