using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Platform;
using CareerPilot.Identity;
using CareerPilot.Managers.Documents;
using CareerPilot.Managers.MyAccount;
using CareerPilot.Managers.ProfilePhotos;
using CareerPilot.Permissions.Platform;
using CareerPilot.Profiles.Platform;
using CareerPilot.Repositories.Companies;
using CareerPilot.Repositories.Documents;
using CareerPilot.Repositories.JobApplications;
using CareerPilot.Repositories.Jobs;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Content;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace CareerPilot.Services.Platform;

/// <summary>Users are global; deleting one erases their personal data the same way the user could do it.</summary>
[Authorize(PlatformPermissions.Default)]
public class PlatformUserAppService : PlatformAppService, IPlatformUserAppService
{
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly ICompanyMembershipRepository _companyMembershipRepository;
    private readonly IResumeDocumentRepository _resumeDocumentRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IJobRepository _jobRepository;
    private readonly ResumeDocumentManager _resumeDocumentManager;
    private readonly PersonalDataManager _personalDataManager;
    private readonly ProfilePhotoManager _profilePhotoManager;
    private readonly IUserAccountService _userAccountService;
    private readonly PlatformMapper _platformMapper;

    public PlatformUserAppService(
        IIdentityUserRepository identityUserRepository,
        ICompanyMembershipRepository companyMembershipRepository,
        IResumeDocumentRepository resumeDocumentRepository,
        IJobApplicationRepository jobApplicationRepository,
        IJobRepository jobRepository,
        ResumeDocumentManager resumeDocumentManager,
        PersonalDataManager personalDataManager,
        ProfilePhotoManager profilePhotoManager,
        IUserAccountService userAccountService,
        PlatformMapper platformMapper
    )
    {
        _identityUserRepository = identityUserRepository;
        _companyMembershipRepository = companyMembershipRepository;
        _resumeDocumentRepository = resumeDocumentRepository;
        _jobApplicationRepository = jobApplicationRepository;
        _jobRepository = jobRepository;
        _resumeDocumentManager = resumeDocumentManager;
        _personalDataManager = personalDataManager;
        _profilePhotoManager = profilePhotoManager;
        _userAccountService = userAccountService;
        _platformMapper = platformMapper;
    }

    public async Task<PagedResultDto<PlatformUserDto>> GetListAsync(PlatformUserListInput input, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var totalCount = await _identityUserRepository.GetCountAsync(input.Filter, cancellationToken: cancellationToken);
        var users = await _identityUserRepository.GetListAsync(
            sorting: $"{nameof(IdentityUser.CreationTime)} desc",
            maxResultCount: input.MaxResultCount,
            skipCount: input.SkipCount,
            filter: input.Filter,
            cancellationToken: cancellationToken
        );

        return new PagedResultDto<PlatformUserDto>(totalCount, users.Select(_platformMapper.ToDto).ToList());
    }

    public async Task<PlatformUserDetailDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var user = await GetUserAsync(id, cancellationToken);

        var memberships = await _companyMembershipRepository.GetActiveListByUserIdAcrossTenantsAsync(id, cancellationToken);
        var companyNames = await GetCompanyNamesAsync(memberships.Select(m => m.TenantId), cancellationToken);
        var resumes = await _resumeDocumentRepository.GetOwnedListAsync(id, 0, PlatformConstants.DetailListSize, cancellationToken);
        var applications = await _jobApplicationRepository.GetOwnedListAsync(
            id, 0, PlatformConstants.DetailListSize, includeDetails: false, cancellationToken);

        return new PlatformUserDetailDto(
            _platformMapper.ToDto(user),
            memberships.Select(m => _platformMapper.ToDto(m, companyNames.GetValueOrDefault(m.TenantId!.Value))).ToList(),
            resumes.Select(_platformMapper.ToDto).ToList(),
            applications.Select(_platformMapper.ToDto).ToList(),
            await _jobRepository.GetPersonalCountAsync(id, cancellationToken)
        );
    }

    [Authorize(PlatformPermissions.Manage)]
    public async Task<PlatformUserDto> SetActivationAsync(
        Guid id,
        PlatformUserActivationDto input,
        CancellationToken cancellationToken = default
    )
    {
        EnsureHostContext();
        EnsureNotOwnAccount(id);

        if (input.IsActive)
        {
            await _userAccountService.ActivateAsync(id, cancellationToken);
        }
        else
        {
            await _userAccountService.DeactivateAsync(id, removePersonalDetails: false, cancellationToken);
        }

        return _platformMapper.ToDto(await GetUserAsync(id, cancellationToken));
    }

    /// <summary>Leaves the user's companies (refused when that would leave a company without an owner) and erases their data.</summary>
    [Authorize(PlatformPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        EnsureNotOwnAccount(id);
        await GetUserAsync(id, cancellationToken);

        await _personalDataManager.LeaveCompaniesAsync(id, cancellationToken);
        await _personalDataManager.DeleteAsync(id, cancellationToken);
        await _userAccountService.DeactivateAsync(id, removePersonalDetails: true, cancellationToken);
    }

    /// <summary>Removes a photo that should not be shown; removing a photo that is not there changes nothing.</summary>
    [Authorize(PlatformPermissions.Manage)]
    public async Task RemovePhotoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        await _profilePhotoManager.DeleteUserAsync(id, cancellationToken);
    }

    public async Task<IRemoteStreamContent> GetResumeFileAsync(Guid resumeId, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var document = await _resumeDocumentRepository.FindAsync(resumeId, cancellationToken: cancellationToken)
                       ?? throw new BusinessException(ExceptionCodes.ResumeDocument.NotFound);
        var file = await _resumeDocumentManager.GetFileAsync(document, cancellationToken);

        return new RemoteStreamContent(file.Content, file.FileName, file.ContentType);
    }

    private async Task<IdentityUser> GetUserAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _identityUserRepository.FindAsync(id, includeDetails: false, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Platform.UserNotFound);
    }

    private void EnsureNotOwnAccount(Guid id)
    {
        if (id == CurrentUser.GetId())
        {
            throw new BusinessException(ExceptionCodes.Platform.OwnAccount);
        }
    }
}
