using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Dtos.Documents;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace CareerPilot.Services.Candidates;

public interface ICandidateResumeAppService : IApplicationService
{
    /// <summary>Stores a new version (PDF/DOCX, checked by content) and queues its analysis.</summary>
    Task<CandidateResumeDto> UploadAsync(Guid candidateId, ResumeDocumentUploadDto input, CancellationToken cancellationToken = default);

    Task<List<CandidateResumeDto>> GetListAsync(Guid candidateId, CancellationToken cancellationToken = default);

    Task<CandidateResumeDto> GetAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default);

    Task<IRemoteStreamContent> GetFileAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default);

    Task<CandidateResumeDto> UpdateDraftAsync(Guid candidateId, Guid id, ResumeParseDraftUpdateDto input, CancellationToken cancellationToken = default);

    /// <summary>Approves the reviewed draft: it becomes the candidate's current resume and is queued for search indexing.</summary>
    Task<CandidateResumeDto> ApproveAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default);

    /// <summary>Queues a failed analysis again.</summary>
    Task<CandidateResumeDto> RetryAnalysisAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default);

    /// <summary>Queues the approved resume for indexing again (after a failure or an embedding model change).</summary>
    Task<CandidateResumeDto> ReindexAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default);
}
