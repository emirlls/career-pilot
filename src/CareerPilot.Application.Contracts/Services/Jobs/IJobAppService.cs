using CareerPilot.Dtos.Jobs;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Jobs;

public interface IJobAppService : IApplicationService
{
    Task<List<JobDto>> GetMineAsync(int skipCount = 0, int maxResultCount = 50, CancellationToken cancellationToken = default);
    Task<JobDto> CreateMineAsync(UpsertJobDto input, CancellationToken cancellationToken = default);
    Task<JobDto> UpdateMineAsync(Guid jobId, UpsertJobDto input, CancellationToken cancellationToken = default);
    Task DeleteMineAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<List<JobDto>> GetCompanyJobsAsync(int skipCount = 0, int maxResultCount = 50, CancellationToken cancellationToken = default);
    Task<JobDto> CreateCompanyJobAsync(UpsertJobDto input, CancellationToken cancellationToken = default);
    Task<JobDto> UpdateCompanyJobAsync(Guid jobId, UpsertJobDto input, CancellationToken cancellationToken = default);
    Task<JobDto> PublishCompanyJobAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<JobDto> CloseCompanyJobAsync(Guid jobId, CancellationToken cancellationToken = default);
}
