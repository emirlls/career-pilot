using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Platform;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace CareerPilot.Services.Platform;

public interface IPlatformUserAppService : IApplicationService
{
    Task<PagedResultDto<PlatformUserDto>> GetListAsync(PlatformUserListInput input, CancellationToken cancellationToken = default);

    Task<PlatformUserDetailDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PlatformUserDto> SetActivationAsync(Guid id, PlatformUserActivationDto input, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task RemovePhotoAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IRemoteStreamContent> GetResumeFileAsync(Guid resumeId, CancellationToken cancellationToken = default);
}
