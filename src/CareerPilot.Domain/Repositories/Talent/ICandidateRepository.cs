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

    /// <summary>Candidates of every company, newest first (platform administration).</summary>
    /// <param name="filter">Case-insensitive text searched in the name, e-mail, headline and location.</param>
    Task<List<Candidate>> GetListAcrossTenantsAsync(
        string? filter,
        Guid? tenantId,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default);

    Task<long> GetCountAcrossTenantsAsync(string? filter, Guid? tenantId, CancellationToken cancellationToken = default);

    /// <summary>The number of candidates of each given company; companies without candidates are left out.</summary>
    Task<Dictionary<Guid, long>> GetCountsByTenantAcrossTenantsAsync(
        IReadOnlyCollection<Guid> tenantIds,
        CancellationToken cancellationToken = default);

    Task<Candidate?> FindAcrossTenantsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>The current company's candidate created when the user applied to one of its postings.</summary>
    Task<Candidate?> FindByApplicantAsync(Guid applicantUserId, CancellationToken cancellationToken = default);

    /// <summary>Candidates linked to the user in every company; the caller decides which data filters apply.</summary>
    Task<List<Candidate>> GetListByApplicantAsync(Guid applicantUserId, CancellationToken cancellationToken = default);
}
