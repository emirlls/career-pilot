using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Talent;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Talent;

public interface ITalentAuditEntryRepository : IRepository<TalentAuditEntry, Guid>
{
    /// <summary>Newest first.</summary>
    Task<List<TalentAuditEntry>> GetListByCandidateAsync(Guid candidateId, int skipCount, int maxResultCount, CancellationToken cancellationToken = default);

    Task<long> GetCountByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default);
}
