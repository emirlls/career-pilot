using CareerPilot.Dtos.Applications;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Applications;

public interface IJobApplicationAppService : IApplicationService
{
    Task<List<JobApplicationDto>> GetMineAsync(int skipCount = 0, int maxResultCount = 50,
        CancellationToken cancellationToken = default);
    Task<JobApplicationDto> CreateAsync(UpsertJobApplicationDto input, CancellationToken cancellationToken = default);
    Task<JobApplicationDto> UpdateAsync(Guid applicationId, UpsertJobApplicationDto input,
        CancellationToken cancellationToken = default);
    Task<JobApplicationDto> ChangeStageAsync(Guid applicationId, ChangeApplicationStageDto input,
        CancellationToken cancellationToken = default);
}
