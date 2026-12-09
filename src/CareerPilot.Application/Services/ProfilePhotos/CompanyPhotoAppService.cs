using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.ProfilePhotos;
using CareerPilot.Managers.Companies;
using CareerPilot.Managers.ProfilePhotos;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Users;

namespace CareerPilot.Services.ProfilePhotos;

[Authorize]
public class CompanyPhotoAppService : CareerPilotAppService, ICompanyPhotoAppService
{
    private readonly ProfilePhotoManager _profilePhotoManager;
    private readonly CompanyMembershipManager _companyMembershipManager;

    public CompanyPhotoAppService(ProfilePhotoManager profilePhotoManager, CompanyMembershipManager companyMembershipManager)
    {
        _profilePhotoManager = profilePhotoManager;
        _companyMembershipManager = companyMembershipManager;
    }

    public async Task SetAsync(ProfilePhotoUploadDto input, CancellationToken cancellationToken = default)
    {
        var tenantId = await GetOwnedCompanyIdAsync(cancellationToken);

        await using var content = input.File.GetStream();
        await _profilePhotoManager.SaveCompanyAsync(tenantId, content, cancellationToken);
    }

    public async Task DeleteAsync(CancellationToken cancellationToken = default)
    {
        var tenantId = await GetOwnedCompanyIdAsync(cancellationToken);
        await _profilePhotoManager.DeleteCompanyAsync(tenantId, cancellationToken);
    }

    private async Task<Guid> GetOwnedCompanyIdAsync(CancellationToken cancellationToken)
    {
        var tenantId = CurrentTenant.Id ?? throw new BusinessException(ExceptionCodes.CompanyInvitation.TenantRequired);
        await _companyMembershipManager.EnsureOwnerAsync(CurrentUser.GetId(), cancellationToken);
        return tenantId;
    }
}
