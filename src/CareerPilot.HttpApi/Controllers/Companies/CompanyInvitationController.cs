using CareerPilot.Dtos.Companies;
using CareerPilot.HttpApi;
using CareerPilot.Permissions;
using CareerPilot.Services.Companies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Companies;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix + "/company-invitation")]
public sealed class CompanyInvitationController : CareerPilotController
{
    private readonly ICompanyInvitationAppService _companyInvitationAppService;

    public CompanyInvitationController(ICompanyInvitationAppService companyInvitationAppService)
    {
        _companyInvitationAppService = companyInvitationAppService;
    }

    [HttpPost("create-invitation")]
    [Authorize(CareerPilotPermissions.Memberships.Invite)]
    public async Task<CompanyInvitationDto> CreateInvitationAsync(
        CreateCompanyInvitationDto input,
        CancellationToken cancellationToken = default) =>
        await _companyInvitationAppService.CreateInvitationAsync(input, cancellationToken);

    [HttpPost("create-initial-owner-invitation")]
    [Authorize(CareerPilotPermissions.Companies.Provision)]
    public async Task<CompanyInvitationDto> CreateInitialOwnerInvitationAsync(
        CreateInitialOwnerInvitationDto input,
        CancellationToken cancellationToken = default) =>
        await _companyInvitationAppService.CreateInitialOwnerInvitationAsync(input, cancellationToken);

    [HttpPost("accept-invitation")]
    public async Task<CompanyMembershipDto> AcceptInvitationAsync(
        AcceptCompanyInvitationDto input,
        CancellationToken cancellationToken = default) =>
        await _companyInvitationAppService.AcceptInvitationAsync(input, cancellationToken);

    [HttpPost("{invitationId:guid}/revoke")]
    [Authorize(CareerPilotPermissions.Memberships.Invite)]
    public async Task RevokeInvitationAsync(Guid invitationId, CancellationToken cancellationToken = default) =>
        await _companyInvitationAppService.RevokeInvitationAsync(invitationId, cancellationToken);
}
