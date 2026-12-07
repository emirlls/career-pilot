using CareerPilot.Dtos.Profiles;
using CareerPilot.HttpApi;
using CareerPilot.Permissions;
using CareerPilot.Services.Profiles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Profiles;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix + "/individual-profile")]
public sealed class IndividualProfileController : CareerPilotController
{
    private readonly IIndividualProfileAppService _individualProfileAppService;

    public IndividualProfileController(IIndividualProfileAppService individualProfileAppService)
    {
        _individualProfileAppService = individualProfileAppService;
    }

    [HttpGet("mine")]
    [Authorize(CareerPilotPermissions.Profiles.Read)]
    public async Task<IndividualProfileDto> GetMineAsync(CancellationToken cancellationToken = default) =>
        await _individualProfileAppService.GetMineAsync(cancellationToken);

    [HttpPut("mine")]
    [Authorize(CareerPilotPermissions.Profiles.Update)]
    public async Task<IndividualProfileDto> UpdateMineAsync(
        UpdateIndividualProfileDto input,
        CancellationToken cancellationToken = default) =>
        await _individualProfileAppService.UpdateMineAsync(input, cancellationToken);
}
