using CareerPilot.Entities.Documents;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Documents;

public interface IResumeParseRepository : IRepository<ResumeParse, Guid>
{
    Task<ResumeParse?> FindOwnedAsync(Guid parseId, Guid userId, CancellationToken cancellationToken = default);
    Task<ResumeParse?> FindLatestOwnedAsync(Guid documentId, Guid userId, CancellationToken cancellationToken = default);
    Task<List<ResumeParse>> GetListOwnedByDocumentAsync(Guid documentId, Guid userId, CancellationToken cancellationToken = default);
    Task<ResumeParse?> FindNextPendingOrStaleAsync(DateTime staleBefore, DateTime now, CancellationToken cancellationToken = default);
}
