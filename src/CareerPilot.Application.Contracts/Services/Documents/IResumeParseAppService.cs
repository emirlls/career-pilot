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

    /// <summary>
    /// Approves the draft: empty profile fields are filled and the chosen sections are merged into the profile
    /// without duplicates; nothing the user entered is overwritten.
    /// </summary>
    Task<ResumeParseDto> ApproveAsync(Guid id, ResumeParseApproveDto input, CancellationToken cancellationToken = default);
}
