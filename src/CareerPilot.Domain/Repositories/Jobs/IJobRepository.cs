using CareerPilot.Entities.Jobs;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Jobs;

public interface IJobRepository : IRepository<Job, Guid>
{
    Task<List<Job>> GetPersonalJobsAsync(Guid ownerUserId, int skipCount, int maxResultCount,
        CancellationToken cancellationToken = default);
    Task<Job?> FindPersonalJobAsync(Guid jobId, Guid ownerUserId, CancellationToken cancellationToken = default);
    Task<List<Job>> GetCompanyJobsAsync(Guid tenantId, int skipCount, int maxResultCount,
        CancellationToken cancellationToken = default);
    Task<Job?> FindCompanyJobAsync(Guid jobId, Guid tenantId, CancellationToken cancellationToken = default);
}
