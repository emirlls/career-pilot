using CareerPilot.Entities.Applications;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Applications;

public interface IJobApplicationRepository : IRepository<JobApplication, Guid>
{
    Task<List<JobApplication>> GetOwnedListAsync(Guid userId, int skipCount, int maxResultCount,
        CancellationToken cancellationToken = default);
    Task<JobApplication?> FindOwnedAsync(Guid applicationId, Guid userId,
        CancellationToken cancellationToken = default);
}
