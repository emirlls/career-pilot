using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Platform;
using CareerPilot.Enums;
using CareerPilot.Managers.Companies;
using CareerPilot.Managers.Jobs;
using CareerPilot.Managers.ProfilePhotos;
using CareerPilot.Permissions.Platform;
using CareerPilot.Profiles.Companies;
using CareerPilot.Profiles.Platform;
using CareerPilot.Repositories.Companies;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Talent;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Identity;
using Volo.Abp.TenantManagement;

namespace CareerPilot.Services.Platform;

/// <summary>Companies are tenants; a new company starts with an invitation for its first owner.</summary>
[Authorize(PlatformPermissions.Default)]
public class PlatformCompanyAppService : PlatformAppService, IPlatformCompanyAppService
{
    private readonly ITenantManager _tenantManager;
    private readonly ICompanyMembershipRepository _companyMembershipRepository;
    private readonly IJobRepository _jobRepository;
    private readonly ICandidateRepository _candidateRepository;
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly CompanyInvitationManager _companyInvitationManager;
    private readonly JobManager _jobManager;
    private readonly ProfilePhotoManager _profilePhotoManager;
    private readonly PlatformMapper _platformMapper;
    private readonly CompanyMapper _companyMapper;

    public PlatformCompanyAppService(
        ITenantManager tenantManager,
        ICompanyMembershipRepository companyMembershipRepository,
        IJobRepository jobRepository,
        ICandidateRepository candidateRepository,
        IIdentityUserRepository identityUserRepository,
        CompanyInvitationManager companyInvitationManager,
        JobManager jobManager,
        ProfilePhotoManager profilePhotoManager,
        PlatformMapper platformMapper,
        CompanyMapper companyMapper
    )
    {
        _tenantManager = tenantManager;
        _companyMembershipRepository = companyMembershipRepository;
        _jobRepository = jobRepository;
        _candidateRepository = candidateRepository;
        _identityUserRepository = identityUserRepository;
        _companyInvitationManager = companyInvitationManager;
        _jobManager = jobManager;
        _profilePhotoManager = profilePhotoManager;
        _platformMapper = platformMapper;
        _companyMapper = companyMapper;
    }

    public async Task<PagedResultDto<PlatformCompanyDto>> GetListAsync(
        PlatformCompanyListInput input,
        CancellationToken cancellationToken = default
    )
    {
        EnsureHostContext();
        var totalCount = await TenantRepository.GetCountAsync(input.Filter, cancellationToken);
        var tenants = await TenantRepository.GetListAsync(
            sorting: $"{nameof(Tenant.CreationTime)} desc",
            maxResultCount: input.MaxResultCount,
            skipCount: input.SkipCount,
            filter: input.Filter,
            includeDetails: false,
            cancellationToken: cancellationToken
        );

        var tenantIds = tenants.Select(t => t.Id).ToList();
        var memberCounts = await _companyMembershipRepository.GetActiveCountsByTenantAcrossTenantsAsync(tenantIds, cancellationToken);
        var jobCounts = await _jobRepository.GetCountsByTenantAcrossTenantsAsync(tenantIds, cancellationToken);
        var candidateCounts = await _candidateRepository.GetCountsByTenantAcrossTenantsAsync(tenantIds, cancellationToken);

        return new PagedResultDto<PlatformCompanyDto>(
            totalCount,
            tenants.Select(t => _platformMapper.ToDto(t, memberCounts, jobCounts, candidateCounts)).ToList()
        );
    }

    public async Task<PlatformCompanyDetailDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var tenant = await GetCompanyAsync(id, cancellationToken);
        var tenantIds = new[] { id };

        var memberships = await _companyMembershipRepository.GetListByTenantAcrossTenantsAsync(id, cancellationToken);
        var users = (await _identityUserRepository.GetListByIdsAsync(memberships.Select(m => m.UserId), cancellationToken: cancellationToken))
            .ToDictionary(u => u.Id);
        var jobs = await _jobRepository.GetListAcrossTenantsAsync(null, null, isPersonal: false, id, 0, PlatformConstants.DetailListSize, cancellationToken);

        var company = _platformMapper.ToDto(
            tenant,
            await _companyMembershipRepository.GetActiveCountsByTenantAcrossTenantsAsync(tenantIds, cancellationToken),
            await _jobRepository.GetCountsByTenantAcrossTenantsAsync(tenantIds, cancellationToken),
            await _candidateRepository.GetCountsByTenantAcrossTenantsAsync(tenantIds, cancellationToken)
        );

        return new PlatformCompanyDetailDto(
            company,
            memberships.Select(m => _platformMapper.ToDto(m, users.GetValueOrDefault(m.UserId))).ToList(),
            jobs.Select(j => _platformMapper.ToDto(j, tenant.Name, ownerUserName: null)).ToList()
        );
    }

    [Authorize(PlatformPermissions.Manage)]
    public async Task<PlatformCompanyCreatedDto> CreateAsync(PlatformCompanyCreateDto input, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        if (await TenantRepository.FindByNameAsync(input.Name.Trim(), includeDetails: false, cancellationToken) is not null)
        {
            throw new BusinessException(ExceptionCodes.Platform.CompanyNameTaken);
        }

        var tenant = await _tenantManager.CreateAsync(input.Name.Trim());
        await TenantRepository.InsertAsync(tenant, autoSave: true, cancellationToken);

        using (CurrentTenant.Change(tenant.Id))
        {
            var created = await _companyInvitationManager.CreateAsync(
                tenant.Id,
                input.OwnerEmail,
                CompanyRole.Owner,
                input.ValidityHours ?? CompanyInvitationConstants.DefaultValidityHours,
                cancellationToken
            );

            var empty = new Dictionary<Guid, int>();
            var none = new Dictionary<Guid, long>();
            return new PlatformCompanyCreatedDto(
                _platformMapper.ToDto(tenant, empty, none, none),
                _companyMapper.ToDto(created.Invitation, created.Token)
            );
        }
    }

    /// <summary>
    /// Soft deletes the company: its members lose access at once, its open postings close and its data stays in the
    /// database, out of reach.
    /// </summary>
    [Authorize(PlatformPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var tenant = await GetCompanyAsync(id, cancellationToken);

        using (CurrentTenant.Change(id))
        {
            var memberships = await _companyMembershipRepository.GetListByTenantAcrossTenantsAsync(id, cancellationToken);
            foreach (var membership in memberships.Where(m => m.IsActive))
            {
                membership.Deactivate();
            }

            await _companyMembershipRepository.UpdateManyAsync(memberships, autoSave: true, cancellationToken);
            await _jobManager.CloseCompanyJobsAsync(cancellationToken);
        }

        await TenantRepository.DeleteAsync(tenant, autoSave: true, cancellationToken);
        await _profilePhotoManager.DeleteCompanyAsync(id, cancellationToken);
    }

    /// <summary>Removes a logo that should not be shown; removing a logo that is not there changes nothing.</summary>
    [Authorize(PlatformPermissions.Manage)]
    public async Task RemovePhotoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        await _profilePhotoManager.DeleteCompanyAsync(id, cancellationToken);
    }
}
