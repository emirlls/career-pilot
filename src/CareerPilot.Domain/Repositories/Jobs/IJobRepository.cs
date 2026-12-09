using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Jobs;
using Volo.Abp.Domain.Repositories;
using CareerPilot.Enums;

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

    /// <summary>Published company jobs of every company that are still open at <paramref name="now"/>, newest first.</summary>
    Task<List<Job>> GetPublishedListAcrossTenantsAsync(DateTime now, int skipCount, int maxResultCount, CancellationToken cancellationToken = default);

    Task<long> GetPublishedCountAcrossTenantsAsync(DateTime now, CancellationToken cancellationToken = default);

    /// <summary>The job if it is a published company job still open at <paramref name="now"/>, whatever its company.</summary>
    Task<Job?> FindPublishedAcrossTenantsAsync(Guid id, DateTime now, CancellationToken cancellationToken = default);

    /// <summary>Every personal job of the user; the caller decides which data filters apply.</summary>
    Task<List<Job>> GetAllPersonalAsync(Guid ownerUserId, CancellationToken cancellationToken = default);

    /// <summary>Jobs of every company and individual, newest first (platform administration).</summary>
    /// <param name="filter">Case-insensitive text searched in the title and the company name.</param>
    Task<List<Job>> GetListAcrossTenantsAsync(
        string? filter,
        JobStatus? status,
        bool? isPersonal,
        Guid? tenantId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default);

    Task<long> GetCountAcrossTenantsAsync(
        string? filter,
        JobStatus? status,
        bool? isPersonal,
        Guid? tenantId,
        CancellationToken cancellationToken = default);

    /// <summary>The number of jobs of each given company; companies without jobs are left out.</summary>
    Task<Dictionary<Guid, long>> GetCountsByTenantAcrossTenantsAsync(
        IReadOnlyCollection<Guid> tenantIds,
        CancellationToken cancellationToken = default);

    Task<Job?> FindAcrossTenantsAsync(Guid id, CancellationToken cancellationToken = default);
}
