using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.IndividualProfiles;
using CareerPilot.Permissions.IndividualProfiles;
using CareerPilot.Services.IndividualProfiles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.IndividualProfiles;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class IndividualProfileController : CareerPilotController, IIndividualProfileAppService
{
    private readonly IIndividualProfileAppService _iIndividualProfileAppService;

    public IndividualProfileController(IIndividualProfileAppService individualProfileAppService)
    {
        _iIndividualProfileAppService = individualProfileAppService;
    }

    [HttpGet("individual-profile/mine")]
    [Authorize(IndividualProfilePermissions.Default)]
    public async Task<IndividualProfileDto> GetMineAsync(CancellationToken cancellationToken = default)
        => await _iIndividualProfileAppService.GetMineAsync(cancellationToken);

    /// <summary>Creates the profile on first save.</summary>
    [HttpPut("individual-profile/mine")]
    [Authorize(IndividualProfilePermissions.Update)]
    public async Task<IndividualProfileDto> UpdateMineAsync(IndividualProfileUpdateDto input, CancellationToken cancellationToken = default)
        => await _iIndividualProfileAppService.UpdateMineAsync(input, cancellationToken);

    /// <summary>Replaces experiences, education, skills, languages, certifications and job preferences.</summary>
    [HttpPut("individual-profile/mine/details")]
    [Authorize(IndividualProfilePermissions.Update)]
    public async Task<IndividualProfileDto> UpdateMyDetailsAsync(
        IndividualProfileDetailsUpdateDto input,
        CancellationToken cancellationToken = default
    ) => await _iIndividualProfileAppService.UpdateMyDetailsAsync(input, cancellationToken);
}
