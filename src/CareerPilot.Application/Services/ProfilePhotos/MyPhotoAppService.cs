using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.ProfilePhotos;
using CareerPilot.Managers.ProfilePhotos;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Users;

namespace CareerPilot.Services.ProfilePhotos;

[Authorize]
public class MyPhotoAppService : CareerPilotAppService, IMyPhotoAppService
{
    private readonly ProfilePhotoManager _profilePhotoManager;

    public MyPhotoAppService(ProfilePhotoManager profilePhotoManager)
    {
        _profilePhotoManager = profilePhotoManager;
    }

    public async Task SetAsync(ProfilePhotoUploadDto input, CancellationToken cancellationToken = default)
    {
        await using var content = input.File.GetStream();
        await _profilePhotoManager.SaveUserAsync(CurrentUser.GetId(), content, cancellationToken);
    }

    public async Task DeleteAsync(CancellationToken cancellationToken = default)
    {
        await _profilePhotoManager.DeleteUserAsync(CurrentUser.GetId(), cancellationToken);
    }
}
