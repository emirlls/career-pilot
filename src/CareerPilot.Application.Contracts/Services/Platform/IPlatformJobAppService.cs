using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Platform;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Platform;

public interface IPlatformJobAppService : IApplicationService
{
    Task<PagedResultDto<PlatformJobDto>> GetListAsync(PlatformJobListInput input, CancellationToken cancellationToken = default);

    Task<PlatformJobDto> CloseAsync(Guid id, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
