using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Candidates;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Candidates;

public interface ICandidateNoteAppService : IApplicationService
{
    Task<CandidateNoteDto> CreateAsync(Guid candidateId, CandidateNoteSaveDto input, CancellationToken cancellationToken = default);

    /// <summary>Only the author changes a note.</summary>
    Task<CandidateNoteDto> UpdateAsync(Guid candidateId, Guid id, CandidateNoteSaveDto input, CancellationToken cancellationToken = default);

    Task<List<CandidateNoteDto>> GetListAsync(Guid candidateId, CancellationToken cancellationToken = default);

    /// <summary>Only the author deletes a note.</summary>
    Task DeleteAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default);
}
