using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Matching;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Matching;

public interface IJobMatchRepository : IRepository<JobMatch, Guid>
{
    Task<JobMatch?> FindOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    Task<List<JobMatch>> GetOwnedListAsync(
        Guid userId,
        Guid? jobId,
        Guid? resumeDocumentId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default
    );

    Task<long> GetOwnedCountAsync(Guid userId, Guid? jobId, Guid? resumeDocumentId, CancellationToken cancellationToken = default);

    /// <summary>The user's matches of a job with one resume analysis that did not fail, newest first.</summary>
    Task<List<JobMatch>> GetReusableAsync(
        Guid userId,
        Guid jobId,
        Guid resumeParseId,
        string scoringVersion,
        CancellationToken cancellationToken = default
    );

    /// <summary>Returns the oldest match that is due (pending and past its next attempt time) or stuck in processing.</summary>
    Task<JobMatch?> FindNextDueAsync(DateTime now, DateTime staleBefore, CancellationToken cancellationToken = default);

    Task<int> DeleteByJobAsync(Guid jobId, CancellationToken cancellationToken = default);

    Task<int> DeleteByResumeDocumentAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default);

    /// <summary>Every match of the user; the caller decides which data filters apply.</summary>
    Task<int> DeleteAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default);
}
