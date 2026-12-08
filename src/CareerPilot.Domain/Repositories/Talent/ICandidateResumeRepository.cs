using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Talent;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Talent;

public interface ICandidateResumeRepository : IRepository<CandidateResume, Guid>
{
    Task<CandidateResume?> FindOfCandidateAsync(Guid id, Guid candidateId, CancellationToken cancellationToken = default);

    /// <summary>Newest version first.</summary>
    Task<List<CandidateResume>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default);

    Task<int> GetLatestVersionAsync(Guid candidateId, CancellationToken cancellationToken = default);

    /// <summary>Which of the candidates have at least one resume version.</summary>
    Task<List<Guid>> GetCandidateIdsWithResumeAsync(IReadOnlyCollection<Guid> candidateIds, CancellationToken cancellationToken = default);

    Task<List<CandidateResume>> GetListByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);

    /// <summary>The oldest resume due for analysis or stuck in it; the caller disables the tenant filter.</summary>
    Task<CandidateResume?> FindNextParseDueAsync(DateTime now, DateTime staleBefore, CancellationToken cancellationToken = default);

    /// <summary>The oldest approved resume due for indexing or stuck in it; the caller disables the tenant filter.</summary>
    Task<CandidateResume?> FindNextIndexDueAsync(DateTime now, DateTime staleBefore, CancellationToken cancellationToken = default);
}
