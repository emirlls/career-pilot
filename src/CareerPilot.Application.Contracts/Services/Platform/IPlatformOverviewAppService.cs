using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Platform;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Platform;

public interface IPlatformOverviewAppService : IApplicationService
{
    Task<PlatformOverviewDto> GetAsync(CancellationToken cancellationToken = default);
}
