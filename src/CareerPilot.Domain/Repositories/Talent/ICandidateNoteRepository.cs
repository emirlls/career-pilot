using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Talent;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Talent;

public interface ICandidateNoteRepository : IRepository<CandidateNote, Guid>
{
    Task<CandidateNote?> FindOfCandidateAsync(Guid id, Guid candidateId, CancellationToken cancellationToken = default);

    /// <summary>Newest first; deleted notes are left out.</summary>
    Task<List<CandidateNote>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default);

    /// <summary>Removes every note of the candidate for good, soft-deleted ones included.</summary>
    Task<int> HardDeleteByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default);
}
