using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Platform;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Platform;

public interface IPlatformCompanyAppService : IApplicationService
{
    Task<PagedResultDto<PlatformCompanyDto>> GetListAsync(PlatformCompanyListInput input, CancellationToken cancellationToken = default);

    Task<PlatformCompanyDetailDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PlatformCompanyCreatedDto> CreateAsync(PlatformCompanyCreateDto input, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task RemovePhotoAsync(Guid id, CancellationToken cancellationToken = default);
}
