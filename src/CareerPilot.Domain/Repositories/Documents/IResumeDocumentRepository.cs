using CareerPilot.Entities.Documents;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Documents;

public interface IResumeDocumentRepository : IRepository<ResumeDocument, Guid>
{
    Task<ResumeDocument?> FindOwnedAsync(Guid documentId, Guid userId, CancellationToken cancellationToken = default);
    Task<List<ResumeDocument>> GetListOwnedAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ResumeDocument?> FindByIdAsync(Guid documentId, CancellationToken cancellationToken = default);
}
