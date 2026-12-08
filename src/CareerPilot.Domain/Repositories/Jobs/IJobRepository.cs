using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Jobs;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Jobs;

public interface IJobRepository : IRepository<Job, Guid>
{
    Task<Job?> FindPersonalAsync(Guid id, Guid ownerUserId, CancellationToken cancellationToken = default);

    Task<List<Job>> GetPersonalListAsync(Guid ownerUserId, int skipCount, int maxResultCount, CancellationToken cancellationToken = default);

    Task<long> GetPersonalCountAsync(Guid ownerUserId, CancellationToken cancellationToken = default);

    /// <summary>Company jobs of the current tenant (the multi-tenant data filter scopes the query).</summary>
    Task<Job?> FindCompanyAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<Job>> GetCompanyListAsync(int skipCount, int maxResultCount, CancellationToken cancellationToken = default);

    Task<long> GetCompanyCountAsync(CancellationToken cancellationToken = default);

    /// <summary>Every personal job of the user; the caller decides which data filters apply.</summary>
    Task<List<Job>> GetAllPersonalAsync(Guid ownerUserId, CancellationToken cancellationToken = default);
}
