using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Talent;

/// <summary>Candidates of the current company tenant: the multi-tenant data filter scopes every query.</summary>
public interface ICandidateRepository : IRepository<Candidate, Guid>
{
    /// <param name="filter">Case-insensitive text searched in the name, e-mail, headline and location.</param>
    Task<List<Candidate>> GetPagedListAsync(
        string? filter,
        string? tag,
        CandidateStatus? status,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default);

    Task<long> GetCountAsync(string? filter, string? tag, CandidateStatus? status, CancellationToken cancellationToken = default);

    /// <summary>The candidates a search compares, most recently changed first.</summary>
    /// <param name="candidateIds">Limits the pool (e.g. to a position's pipeline); <c>null</c> for everyone.</param>
    Task<List<Candidate>> GetSearchPoolAsync(
        bool includeArchived,
        string? tag,
        IReadOnlyCollection<Guid>? candidateIds,
        int maxCount,
        CancellationToken cancellationToken = default);
}
