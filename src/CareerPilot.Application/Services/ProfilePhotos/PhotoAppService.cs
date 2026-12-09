using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Managers.ProfilePhotos;
using CareerPilot.Models.ProfilePhotos;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Content;

namespace CareerPilot.Services.ProfilePhotos;

[AllowAnonymous]
public class PhotoAppService : CareerPilotAppService, IPhotoAppService
{
    private readonly ProfilePhotoManager _profilePhotoManager;

    public PhotoAppService(ProfilePhotoManager profilePhotoManager)
    {
        _profilePhotoManager = profilePhotoManager;
    }

    public async Task<IRemoteStreamContent?> GetUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return ToContent(await _profilePhotoManager.GetUserAsync(userId, cancellationToken));
    }

    public async Task<IRemoteStreamContent?> GetCompanyAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return ToContent(await _profilePhotoManager.GetCompanyAsync(tenantId, cancellationToken));
    }

    private static RemoteStreamContent? ToContent(ProfilePhotoFile? file)
    {
        return file is null ? null : new RemoteStreamContent(file.Content, null, file.ContentType);
    }
}
