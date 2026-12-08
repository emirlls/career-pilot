using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Documents;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace CareerPilot.Services.Documents;

public interface IResumeDocumentAppService : IApplicationService
{
    Task<ResumeDocumentDto> UploadAsync(ResumeDocumentUploadDto input, CancellationToken cancellationToken = default);

    Task<PagedResultDto<ResumeDocumentDto>> GetListAsync(ResumeDocumentListInput input, CancellationToken cancellationToken = default);

    Task<ResumeDocumentDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IRemoteStreamContent> GetFileAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Makes the document the default resume; the first upload is the default until another is chosen.</summary>
    Task<ResumeDocumentDto> SetDefaultAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Deletes the document, its parses and their stored files.</summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
