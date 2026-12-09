using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.ProfilePhotos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.ProfilePhotos;

/// <summary>The signed-in user's own profile photo.</summary>
public interface IMyPhotoAppService : IApplicationService
{
    Task SetAsync(ProfilePhotoUploadDto input, CancellationToken cancellationToken = default);

    Task DeleteAsync(CancellationToken cancellationToken = default);
}
