using CareerPilot.Constants;
using CareerPilot.Dtos.Companies;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums.Companies;
using CareerPilot.Permissions;
using CareerPilot.Repositories.Companies;
using Volo.Abp;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;
using Volo.Abp.TenantManagement;
using Volo.Abp.Users;

namespace CareerPilot.Services.Companies;

public class CompanyInvitationAppService : CareerPilotAppService, ICompanyInvitationAppService
{
    private readonly ICompanyMembershipRepository companyMembershipRepository;
    private readonly ICompanyInvitationRepository companyInvitationRepository;
    private readonly ITenantRepository tenantRepository;
    private readonly IIdentityUserRepository identityUserRepository;
    private readonly ICurrentTenant currentTenant;
    private readonly IPermissionDataSeeder permissionDataSeeder;
    private readonly ICompanyInvitationTokenGenerator companyInvitationTokenGenerator;

    public CompanyInvitationAppService(
        ICompanyMembershipRepository companyMembershipRepository,
        ICompanyInvitationRepository companyInvitationRepository,
        ITenantRepository tenantRepository,
        IIdentityUserRepository identityUserRepository,
        ICurrentTenant currentTenant,
        IPermissionDataSeeder permissionDataSeeder,
        ICompanyInvitationTokenGenerator companyInvitationTokenGenerator)
    {
        this.companyMembershipRepository = companyMembershipRepository;
        this.companyInvitationRepository = companyInvitationRepository;
        this.tenantRepository = tenantRepository;
        this.identityUserRepository = identityUserRepository;
        this.currentTenant = currentTenant;
        this.permissionDataSeeder = permissionDataSeeder;
        this.companyInvitationTokenGenerator = companyInvitationTokenGenerator;
    }

    public async Task<CompanyInvitationDto> CreateInvitationAsync(
        CreateCompanyInvitationDto input,
        CancellationToken cancellationToken = default)
    {
        var tenantId = currentTenant.Id
            ?? throw new BusinessException(ExceptionCodes.CompanyInvitation.TenantRequired);
        await EnsureCurrentUserIsOwnerAsync(cancellationToken);
        return await CreateInvitationForTenantAsync(tenantId, input, cancellationToken);
    }

    public async Task<CompanyInvitationDto> CreateInitialOwnerInvitationAsync(
        CreateInitialOwnerInvitationDto input,
        CancellationToken cancellationToken = default)
    {
        if (await tenantRepository.FindAsync(input.TenantId, cancellationToken: cancellationToken) is null)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.TenantNotFound);
        }

        var ownerInput = new CreateCompanyInvitationDto
        {
            Email = input.Email,
            Role = CompanyRole.Owner,
            ValidityHours = input.ValidityHours
        };

        using (currentTenant.Change(input.TenantId))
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
        var tokenHash = companyInvitationTokenGenerator.Hash(input.Token);
        var invitation = await companyInvitationRepository.FindByTokenHashAcrossTenantsAsync(tokenHash, cancellationToken);
        if (invitation?.TenantId is not Guid tenantId)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.NotFound);
        }

        using (currentTenant.Change(tenantId))
        {
            invitation.Accept(userId, user.Email!, Clock.Now);
            var membership = await companyMembershipRepository.FindByTenantAndUserIdAsync(tenantId, userId, cancellationToken);
            if (membership is null)
            {
                membership = new CompanyMembership(
                    GuidGenerator.Create(), tenantId, userId, invitation.Role, Clock.Now);
                await companyMembershipRepository.InsertAsync(membership, cancellationToken: cancellationToken);
            }
            else if (!membership.IsActive)
            {
                membership.Reactivate();
                membership.ChangeRole(invitation.Role);
                await companyMembershipRepository.UpdateAsync(membership, cancellationToken: cancellationToken);
            }
            else
            {
                throw new BusinessException(ExceptionCodes.CompanyMembership.AlreadyActive);
            }

            await companyInvitationRepository.UpdateAsync(invitation, autoSave: true, cancellationToken);
            await permissionDataSeeder.SeedAsync(
                UserPermissionValueProvider.ProviderName,
                userId.ToString("D"),
                CareerPilotPermissions.GetPermissionsForRole(invitation.Role),
                tenantId);

            return new CompanyMembershipDto(tenantId, membership.Role, membership.JoinedAt);
        }
    }

    public async Task RevokeInvitationAsync(Guid invitationId, CancellationToken cancellationToken = default)
    {
        await EnsureCurrentUserIsOwnerAsync(cancellationToken);
        var invitation = await companyInvitationRepository.GetAsync(invitationId, cancellationToken: cancellationToken);
        invitation.Revoke();
        await companyInvitationRepository.UpdateAsync(invitation, autoSave: true, cancellationToken);
    }

    private async Task<IdentityUser> GetVerifiedCurrentUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        using (currentTenant.Change(null))
        {
            var user = await identityUserRepository.FindAsync(userId, cancellationToken: cancellationToken);
            if (user is null || !user.EmailConfirmed || string.IsNullOrWhiteSpace(user.Email))
            {
                throw new BusinessException(ExceptionCodes.CompanyInvitation.VerifiedUserEmailRequired);
            }

            return user;
        }
    }

    private async Task EnsureCurrentUserIsOwnerAsync(CancellationToken cancellationToken)
    {
        var tenantId = currentTenant.Id;
        if (tenantId is null)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.TenantRequired);
        }

        var membership = await companyMembershipRepository.FindByTenantAndUserIdAsync(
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
        var generatedToken = companyInvitationTokenGenerator.Generate();
        var invitation = new CompanyInvitation(
            GuidGenerator.Create(), tenantId, input.Email, generatedToken.Hash, input.Role,
            now.AddHours(input.ValidityHours), now);

        await companyInvitationRepository.InsertAsync(invitation, autoSave: true, cancellationToken);
        return new CompanyInvitationDto(
            invitation.Id, tenantId, invitation.Email, invitation.Role,
            invitation.ExpiresAt, false, false, generatedToken.Value);
    }
}
