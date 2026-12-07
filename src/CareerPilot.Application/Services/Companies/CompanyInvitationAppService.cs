using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Companies;
using CareerPilot.Enums;
using CareerPilot.Managers.Companies;
using CareerPilot.Permissions;
using CareerPilot.Permissions.Companies;
using CareerPilot.Permissions.CompanyMemberships;
using CareerPilot.Profiles.Companies;
using CareerPilot.Repositories.Companies;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.TenantManagement;
using Volo.Abp.Users;

namespace CareerPilot.Services.Companies;

[Authorize]
public class CompanyInvitationAppService : CareerPilotAppService, ICompanyInvitationAppService
{
    private readonly ICompanyInvitationRepository _iCompanyInvitationRepository;
    private readonly CompanyInvitationManager _companyInvitationManager;
    private readonly CompanyMembershipManager _companyMembershipManager;
    private readonly ITenantRepository _iTenantRepository;
    private readonly IIdentityUserRepository _iIdentityUserRepository;
    private readonly IPermissionDataSeeder _iPermissionDataSeeder;
    private readonly CompanyMapper _companyMapper;

    public CompanyInvitationAppService(
        ICompanyInvitationRepository companyInvitationRepository,
        CompanyInvitationManager companyInvitationManager,
        CompanyMembershipManager companyMembershipManager,
        ITenantRepository tenantRepository,
        IIdentityUserRepository identityUserRepository,
        IPermissionDataSeeder permissionDataSeeder,
        CompanyMapper companyMapper
    )
    {
        _iCompanyInvitationRepository = companyInvitationRepository;
        _companyInvitationManager = companyInvitationManager;
        _companyMembershipManager = companyMembershipManager;
        _iTenantRepository = tenantRepository;
        _iIdentityUserRepository = identityUserRepository;
        _iPermissionDataSeeder = permissionDataSeeder;
        _companyMapper = companyMapper;
    }

    [Authorize(CompanyMembershipPermissions.Invite)]
    public async Task<CompanyInvitationDto> CreateAsync(CompanyInvitationCreateDto input, CancellationToken cancellationToken = default)
    {
        var tenantId = GetRequiredTenantId();
        await _companyMembershipManager.EnsureOwnerAsync(CurrentUser.GetId(), cancellationToken);

        var created = await _companyInvitationManager.CreateAsync(
            tenantId,
            input.Email,
            input.Role,
            input.ValidityHours ?? CompanyInvitationConstants.DefaultValidityHours,
            cancellationToken
        );

        return _companyMapper.ToDto(created.Invitation, created.Token);
    }

    [Authorize(CompanyPermissions.Provision)]
    public async Task<CompanyInvitationDto> CreateOwnerAsync(
        CompanyOwnerInvitationCreateDto input,
        CancellationToken cancellationToken = default
    )
    {
        if (await _iTenantRepository.FindAsync(input.TenantId, includeDetails: false, cancellationToken) is null)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.TenantNotFound);
        }

        using (CurrentTenant.Change(input.TenantId))
        {
            var created = await _companyInvitationManager.CreateAsync(
                input.TenantId,
                input.Email,
                CompanyRole.Owner,
                input.ValidityHours ?? CompanyInvitationConstants.DefaultValidityHours,
                cancellationToken
            );

            return _companyMapper.ToDto(created.Invitation, created.Token);
        }
    }

    public async Task<CompanyMembershipDto> AcceptAsync(CompanyInvitationAcceptDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var verifiedEmail = await GetVerifiedEmailAsync(userId, cancellationToken);
        var invitation = await _companyInvitationManager.GetByTokenAsync(input.Token, cancellationToken);
        var tenantId = invitation.TenantId!.Value;

        using (CurrentTenant.Change(tenantId))
        {
            var membership = await _companyMembershipManager.JoinAsync(invitation, userId, verifiedEmail, cancellationToken);
            await _iPermissionDataSeeder.SeedAsync(
                UserPermissionValueProvider.ProviderName,
                userId.ToString(),
                CareerPilotPermissions.GetCompanyRolePermissions(membership.Role),
                tenantId
            );

            return _companyMapper.ToDto(membership);
        }
    }

    [Authorize(CompanyMembershipPermissions.Invite)]
    public async Task RevokeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        GetRequiredTenantId();
        await _companyMembershipManager.EnsureOwnerAsync(CurrentUser.GetId(), cancellationToken);

        var invitation = await _iCompanyInvitationRepository.FindAsync(id, cancellationToken: cancellationToken)
                         ?? throw new BusinessException(ExceptionCodes.CompanyInvitation.NotFound);
        invitation.Revoke();
        await _iCompanyInvitationRepository.UpdateAsync(invitation, autoSave: true, cancellationToken);
    }

    private Guid GetRequiredTenantId()
    {
        return CurrentTenant.Id ?? throw new BusinessException(ExceptionCodes.CompanyInvitation.TenantRequired);
    }

    /// <summary>Users are global (host side); an invitation can only be accepted with a confirmed e-mail address.</summary>
    private async Task<string> GetVerifiedEmailAsync(Guid userId, CancellationToken cancellationToken)
    {
        using (CurrentTenant.Change(null))
        {
            var user = await _iIdentityUserRepository.FindAsync(userId, includeDetails: false, cancellationToken);
            if (user is null || !user.EmailConfirmed || string.IsNullOrWhiteSpace(user.Email))
            {
                throw new BusinessException(ExceptionCodes.CompanyInvitation.VerifiedUserEmailRequired);
            }

            return user.Email;
        }
    }
}
