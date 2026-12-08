using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Companies;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Companies;

public interface ICompanyInvitationAppService : IApplicationService
{
    /// <summary>Invites a member into the current company; only an active owner may invite.</summary>
    Task<CompanyInvitationDto> CreateAsync(CompanyInvitationCreateDto input, CancellationToken cancellationToken = default);

    /// <summary>Invites the first owner of a provisioned company tenant (host administrators).</summary>
    Task<CompanyInvitationDto> CreateOwnerAsync(CompanyOwnerInvitationCreateDto input, CancellationToken cancellationToken = default);

    Task<CompanyMembershipDto> AcceptAsync(CompanyInvitationAcceptDto input, CancellationToken cancellationToken = default);

    Task RevokeAsync(Guid id, CancellationToken cancellationToken = default);
}
