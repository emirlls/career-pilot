using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Documents;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Documents;

public interface IResumeParseRepository : IRepository<ResumeParse, Guid>
{
    Task<ResumeParse?> FindOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    Task<List<ResumeParse>> GetOwnedListByDocumentAsync(Guid resumeDocumentId, Guid userId, CancellationToken cancellationToken = default);

    Task<List<ResumeParse>> GetListByDocumentAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default);

    /// <summary>Returns the oldest parse that is due (pending and past its next attempt time) or stuck in processing.</summary>
    Task<ResumeParse?> FindNextDueAsync(DateTime now, DateTime staleBefore, CancellationToken cancellationToken = default);
}
