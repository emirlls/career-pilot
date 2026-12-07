using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Documents;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Documents;

public interface IResumeParseAppService : IApplicationService
{
    /// <summary>Queues a new parse version of the document; poll <see cref="GetAsync"/> for the result.</summary>
    Task<ResumeParseDto> CreateAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default);

    Task<ResumeParseDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<ResumeParseSummaryDto>> GetListAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default);

    Task<ResumeParseDto> UpdateDraftAsync(Guid id, ResumeParseDraftUpdateDto input, CancellationToken cancellationToken = default);

    /// <summary>Approves the draft and fills the empty profile fields from it.</summary>
    Task<ResumeParseDto> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
}
