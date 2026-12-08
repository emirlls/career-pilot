using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Platform;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace CareerPilot.Services.Platform;

public interface IPlatformCandidateAppService : IApplicationService
{
    Task<PagedResultDto<PlatformCandidateDto>> GetListAsync(PlatformCandidateListInput input, CancellationToken cancellationToken = default);

    Task<List<PlatformCandidateResumeDto>> GetResumesAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IRemoteStreamContent> GetResumeFileAsync(Guid id, Guid resumeId, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
