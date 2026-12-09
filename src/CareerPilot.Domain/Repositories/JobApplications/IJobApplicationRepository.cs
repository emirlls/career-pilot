using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.JobApplications;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.JobApplications;

public interface IJobApplicationRepository : IRepository<JobApplication, Guid>
{
    Task<JobApplication?> FindOwnedAsync(Guid id, Guid userId, bool includeDetails = true, CancellationToken cancellationToken = default);

    Task<List<JobApplication>> GetOwnedListAsync(
        Guid userId,
        int skipCount,
        int maxResultCount,
        bool includeDetails = true,
        CancellationToken cancellationToken = default);

    Task<long> GetOwnedCountAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Every application of the user with its history; the caller decides which data filters apply.</summary>
    /// <summary>The user's application to the given job, if there is one.</summary>
    Task<JobApplication?> FindOwnedByJobAsync(Guid userId, Guid jobId, CancellationToken cancellationToken = default);

    Task<List<JobApplication>> GetAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default);
}
