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

    Task<ResumeDocument?> FindDefaultAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>The user's most recently uploaded document other than <paramref name="excludedId"/>.</summary>
    Task<ResumeDocument?> FindLatestOwnedAsync(Guid userId, Guid excludedId, CancellationToken cancellationToken = default);

    Task<long> GetOwnedCountAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Every document of the user; the caller decides which data filters apply.</summary>
    Task<List<ResumeDocument>> GetAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default);
}
