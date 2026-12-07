using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Documents;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Documents;

public interface IResumeDocumentRepository : IRepository<ResumeDocument, Guid>
{
    Task<ResumeDocument?> FindOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    Task<List<ResumeDocument>> GetOwnedListAsync(Guid userId, int skipCount, int maxResultCount, CancellationToken cancellationToken = default);

    Task<long> GetOwnedCountAsync(Guid userId, CancellationToken cancellationToken = default);
}
