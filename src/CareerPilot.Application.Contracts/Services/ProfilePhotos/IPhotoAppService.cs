using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace CareerPilot.Services.ProfilePhotos;

/// <summary>Public reads of photos and logos, for anyone who sees the name next to them; null when there is none.</summary>
public interface IPhotoAppService : IApplicationService
{
    Task<IRemoteStreamContent?> GetUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IRemoteStreamContent?> GetCompanyAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
