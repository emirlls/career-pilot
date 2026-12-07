using CareerPilot.Dtos.Profiles;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Profiles;

public interface IIndividualProfileAppService : IApplicationService
{
    Task<IndividualProfileDto> GetMineAsync(CancellationToken cancellationToken = default);
    Task<IndividualProfileDto> UpdateMineAsync(UpdateIndividualProfileDto input, CancellationToken cancellationToken = default);
}
