using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.MyAccount;
using CareerPilot.Enums;
using CareerPilot.Permissions.MyAccount;
using CareerPilot.Services.MyAccount;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.MyAccount;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class MyAccountController : CareerPilotController, IMyAccountAppService
{
    private readonly IMyAccountAppService _iMyAccountAppService;

    public MyAccountController(IMyAccountAppService myAccountAppService)
    {
        _iMyAccountAppService = myAccountAppService;
    }

    [HttpGet("my-account/onboarding")]
    [Authorize(MyAccountPermissions.Default)]
    public async Task<OnboardingDto> GetOnboardingAsync(CancellationToken cancellationToken = default)
        => await _iMyAccountAppService.GetOnboardingAsync(cancellationToken);

    [HttpGet("my-account/consents")]
    [Authorize(MyAccountPermissions.Default)]
    public async Task<List<ConsentDto>> GetConsentsAsync(CancellationToken cancellationToken = default)
        => await _iMyAccountAppService.GetConsentsAsync(cancellationToken);

    [HttpPost("my-account/consents")]
    [Authorize(MyAccountPermissions.Manage)]
    public async Task<ConsentDto> AcceptConsentAsync(ConsentAcceptDto input, CancellationToken cancellationToken = default)
        => await _iMyAccountAppService.AcceptConsentAsync(input, cancellationToken);

    [HttpDelete("my-account/consents/{type}")]
    [Authorize(MyAccountPermissions.Manage)]
    public async Task<ConsentDto> WithdrawConsentAsync(ConsentType type, CancellationToken cancellationToken = default)
        => await _iMyAccountAppService.WithdrawConsentAsync(type, cancellationToken);

    /// <summary>Leaves every company and blocks sign-in; the data is kept.</summary>
    [HttpPost("my-account/deactivate")]
    [Authorize(MyAccountPermissions.Manage)]
    public async Task DeactivateAsync(CancellationToken cancellationToken = default)
        => await _iMyAccountAppService.DeactivateAsync(cancellationToken);

    /// <summary>Irreversibly deletes the personal data and deactivates the account; the body must carry the confirmation text.</summary>
    [HttpPost("my-account/personal-data/deletion")]
    [Authorize(MyAccountPermissions.Manage)]
    public async Task<PersonalDataDeletionDto> DeletePersonalDataAsync(
        PersonalDataDeletionRequestDto input,
        CancellationToken cancellationToken = default
    ) => await _iMyAccountAppService.DeletePersonalDataAsync(input, cancellationToken);
}
