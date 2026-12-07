using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.IndividualProfiles;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.IndividualProfiles;

public interface IIndividualProfileAppService : IApplicationService
{
    Task<IndividualProfileDto> GetMineAsync(CancellationToken cancellationToken = default);

    /// <summary>Creates the profile on first save.</summary>
    Task<IndividualProfileDto> UpdateMineAsync(IndividualProfileUpdateDto input, CancellationToken cancellationToken = default);
}
