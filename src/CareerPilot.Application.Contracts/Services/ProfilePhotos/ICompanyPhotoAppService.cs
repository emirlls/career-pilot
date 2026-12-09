using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.ProfilePhotos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.ProfilePhotos;

/// <summary>The logo of the selected company; only its owners change it.</summary>
public interface ICompanyPhotoAppService : IApplicationService
{
    Task SetAsync(ProfilePhotoUploadDto input, CancellationToken cancellationToken = default);

    Task DeleteAsync(CancellationToken cancellationToken = default);
}
