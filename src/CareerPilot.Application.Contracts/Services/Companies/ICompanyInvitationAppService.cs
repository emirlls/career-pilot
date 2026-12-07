using CareerPilot.Dtos.Companies;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Companies;

public interface ICompanyInvitationAppService : IApplicationService
{
    Task<CompanyInvitationDto> CreateInvitationAsync(CreateCompanyInvitationDto input, CancellationToken cancellationToken = default);
    Task<CompanyInvitationDto> CreateInitialOwnerInvitationAsync(CreateInitialOwnerInvitationDto input, CancellationToken cancellationToken = default);
    Task<CompanyMembershipDto> AcceptInvitationAsync(AcceptCompanyInvitationDto input, CancellationToken cancellationToken = default);
    Task RevokeInvitationAsync(Guid invitationId, CancellationToken cancellationToken = default);
}
