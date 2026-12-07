using CareerPilot.Dtos.Documents;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Documents;

public interface IResumeDocumentAppService : IApplicationService
{
    Task<ResumeDocumentDto> UploadAsync(string fileName, Stream content, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ResumeDocumentDto>> GetMineAsync(CancellationToken cancellationToken = default);
    Task<ResumeDocumentDownload> DownloadMineAsync(Guid documentId, CancellationToken cancellationToken = default);
    Task DeleteMineAsync(Guid documentId, CancellationToken cancellationToken = default);
}
