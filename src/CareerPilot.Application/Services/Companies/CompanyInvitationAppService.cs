using CareerPilot.Constants;
using CareerPilot.Dtos.Companies;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums.Companies;
using CareerPilot.Permissions;
using CareerPilot.Repositories.Companies;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;
using Volo.Abp.TenantManagement;
using Volo.Abp.Users;

namespace CareerPilot.Services.Companies;

[Authorize]
public sealed class CompanyInvitationAppService : CareerPilotAppService, ICompanyInvitationAppService
{
    private readonly ICompanyMembershipRepository _memberships;
    private readonly ICompanyInvitationRepository _invitations;
    private readonly ITenantRepository _tenants;
    private readonly IIdentityUserRepository _users;
    private readonly ICurrentTenant _currentTenant;
    private readonly IPermissionDataSeeder _permissionDataSeeder;
    private readonly ICompanyInvitationTokenGenerator _tokenGenerator;

    public CompanyInvitationAppService(
        ICompanyMembershipRepository memberships,
        ICompanyInvitationRepository invitations,
        ITenantRepository tenants,
        IIdentityUserRepository users,
        ICurrentTenant currentTenant,
        IPermissionDataSeeder permissionDataSeeder,
        ICompanyInvitationTokenGenerator tokenGenerator)
    {
        _memberships = memberships;
        _invitations = invitations;
        _tenants = tenants;
        _users = users;
        _currentTenant = currentTenant;
        _permissionDataSeeder = permissionDataSeeder;
        _tokenGenerator = tokenGenerator;
    }

    [Authorize(CareerPilotPermissions.Memberships.Invite)]
    public async Task<CompanyInvitationDto> CreateInvitationAsync(
        CreateCompanyInvitationDto input,
        CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.Id
            ?? throw new BusinessException(ExceptionCodes.CompanyInvitation.TenantRequired);
        await EnsureCurrentUserIsOwnerAsync(cancellationToken);
        return await CreateInvitationForTenantAsync(tenantId, input, cancellationToken);
    }

    [Authorize(CareerPilotPermissions.Companies.Provision)]
    public async Task<CompanyInvitationDto> CreateInitialOwnerInvitationAsync(
        CreateInitialOwnerInvitationDto input,
        CancellationToken cancellationToken = default)
    {
        if (await _tenants.FindAsync(input.TenantId, cancellationToken: cancellationToken) is null)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.TenantNotFound);
        }

        var ownerInput = new CreateCompanyInvitationDto
        {
            Email = input.Email,
            Role = CompanyRole.Owner,
            ValidityHours = input.ValidityHours
        };

        using (_currentTenant.Change(input.TenantId))
        {
            return await CreateInvitationForTenantAsync(input.TenantId, ownerInput, cancellationToken);
        }
    }

    public async Task<CompanyMembershipDto> AcceptInvitationAsync(
        AcceptCompanyInvitationDto input,
        CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var user = await GetVerifiedCurrentUserAsync(userId, cancellationToken);
        var tokenHash = _tokenGenerator.Hash(input.Token);
        var invitation = await _invitations.FindByTokenHashAcrossTenantsAsync(tokenHash, cancellationToken);
        if (invitation?.TenantId is not Guid tenantId)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.NotFound);
        }

        using (_currentTenant.Change(tenantId))
        {
            invitation.Accept(userId, user.Email!, Clock.Now);
            var membership = await _memberships.FindByTenantAndUserIdAsync(tenantId, userId, cancellationToken);
            if (membership is null)
            {
                membership = new CompanyMembership(
                    GuidGenerator.Create(), tenantId, userId, invitation.Role, Clock.Now);
                await _memberships.InsertAsync(membership, cancellationToken: cancellationToken);
            }
            else if (!membership.IsActive)
            {
                membership.Reactivate();
                membership.ChangeRole(invitation.Role);
                await _memberships.UpdateAsync(membership, cancellationToken: cancellationToken);
            }
            else
            {
                throw new BusinessException(ExceptionCodes.CompanyMembership.AlreadyActive);
            }

            await _invitations.UpdateAsync(invitation, autoSave: true, cancellationToken);
            await _permissionDataSeeder.SeedAsync(
                UserPermissionValueProvider.ProviderName,
                userId.ToString("D"),
                CareerPilotPermissions.GetPermissionsForRole(invitation.Role),
                tenantId);

            return new CompanyMembershipDto(tenantId, membership.Role, membership.JoinedAt);
        }
    }

    [Authorize(CareerPilotPermissions.Memberships.Invite)]
    public async Task RevokeInvitationAsync(Guid invitationId, CancellationToken cancellationToken = default)
    {
        await EnsureCurrentUserIsOwnerAsync(cancellationToken);
        var invitation = await _invitations.GetAsync(invitationId, cancellationToken: cancellationToken);
        invitation.Revoke();
        await _invitations.UpdateAsync(invitation, autoSave: true, cancellationToken);
    }

    private async Task<IdentityUser> GetVerifiedCurrentUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        using (_currentTenant.Change(null))
        {
            var user = await _users.FindAsync(userId, cancellationToken: cancellationToken);
            if (user is null || !user.EmailConfirmed || string.IsNullOrWhiteSpace(user.Email))
            {
                throw new BusinessException(ExceptionCodes.CompanyInvitation.VerifiedUserEmailRequired);
            }

            return user;
        }
    }

    private async Task EnsureCurrentUserIsOwnerAsync(CancellationToken cancellationToken)
    {
        var tenantId = _currentTenant.Id;
        if (tenantId is null)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.TenantRequired);
        }

        var membership = await _memberships.FindByTenantAndUserIdAsync(
            tenantId.Value, CurrentUser.GetId(), cancellationToken);
        if (membership?.Role != CompanyRole.Owner)
        {
            throw new BusinessException(ExceptionCodes.CompanyMembership.OwnerRequired);
        }
    }

    private async Task<CompanyInvitationDto> CreateInvitationForTenantAsync(
        Guid tenantId,
        CreateCompanyInvitationDto input,
        CancellationToken cancellationToken)
    {
        var now = Clock.Now;
        var generatedToken = _tokenGenerator.Generate();
        var invitation = new CompanyInvitation(
            GuidGenerator.Create(), tenantId, input.Email, generatedToken.Hash, input.Role,
            now.AddHours(input.ValidityHours), now);

        await _invitations.InsertAsync(invitation, autoSave: true, cancellationToken);
        return new CompanyInvitationDto(
            invitation.Id, tenantId, invitation.Email, invitation.Role,
            invitation.ExpiresAt, false, false, generatedToken.Value);
    }
}
