using CareerPilot.Dtos.Documents;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Documents;

public interface IResumeParseAppService : IApplicationService
{
    Task<ResumeParseDto> RequestAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default);
    Task<ResumeParseDto> GetAsync(Guid parseId, CancellationToken cancellationToken = default);
    Task<ResumeParseDto> UpdateDraftAsync(Guid parseId, UpdateResumeParseDraftDto input, CancellationToken cancellationToken = default);
    Task<ResumeParseDto> ApproveAsync(Guid parseId, CancellationToken cancellationToken = default);
}
