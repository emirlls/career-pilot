using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Companies;
using CareerPilot.Permissions.Companies;
using CareerPilot.Permissions.CompanyMemberships;
using CareerPilot.Services.Companies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Companies;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class CompanyInvitationController : CareerPilotController, ICompanyInvitationAppService
{
    private readonly ICompanyInvitationAppService _iCompanyInvitationAppService;

    public CompanyInvitationController(ICompanyInvitationAppService companyInvitationAppService)
    {
        _iCompanyInvitationAppService = companyInvitationAppService;
    }

    /// <summary>Invites a member into the current company. The token is returned only in this response.</summary>
    [HttpPost("company-invitations")]
    [Authorize(CompanyMembershipPermissions.Invite)]
    public async Task<CompanyInvitationDto> CreateAsync(CompanyInvitationCreateDto input, CancellationToken cancellationToken = default)
        => await _iCompanyInvitationAppService.CreateAsync(input, cancellationToken);

    /// <summary>Invites the first owner of a provisioned company tenant.</summary>
    [HttpPost("company-invitations/owner")]
    [Authorize(CompanyPermissions.Provision)]
    public async Task<CompanyInvitationDto> CreateOwnerAsync(
        CompanyOwnerInvitationCreateDto input,
        CancellationToken cancellationToken = default)
        => await _iCompanyInvitationAppService.CreateOwnerAsync(input, cancellationToken);

    /// <summary>Joins the company of the invitation; needs a confirmed e-mail address matching the invitation.</summary>
    [HttpPost("company-invitations/accept")]
    public async Task<CompanyMembershipDto> AcceptAsync(CompanyInvitationAcceptDto input, CancellationToken cancellationToken = default)
        => await _iCompanyInvitationAppService.AcceptAsync(input, cancellationToken);

    /// <summary>Revokes an unused invitation of the current company.</summary>
    [HttpDelete("company-invitations/{id:guid}")]
    [Authorize(CompanyMembershipPermissions.Invite)]
    public async Task RevokeAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iCompanyInvitationAppService.RevokeAsync(id, cancellationToken);
}
