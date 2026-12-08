using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Dashboard;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Dashboard;

public interface IIndividualDashboardAppService : IApplicationService
{
    Task<IndividualDashboardDto> GetMineAsync(CancellationToken cancellationToken = default);
}
