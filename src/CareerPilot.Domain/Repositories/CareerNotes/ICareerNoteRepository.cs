using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.CareerNotes;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.CareerNotes;

public interface ICareerNoteRepository : IRepository<CareerNote, Guid>
{
    Task<CareerNote?> FindOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    /// <param name="filter">Case-insensitive text searched in the title and content.</param>
    Task<List<CareerNote>> GetOwnedListAsync(
        Guid userId,
        Guid? jobId,
        string? filter,
        int skipCount,
        int maxResultCount,
        CancellationToken cancellationToken = default);

    Task<long> GetOwnedCountAsync(Guid userId, Guid? jobId = null, string? filter = null, CancellationToken cancellationToken = default);

    /// <summary>Every note of the user; the caller decides which data filters apply.</summary>
    Task<List<CareerNote>> GetAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Unlinks the notes from a deleted job; the notes themselves stay.</summary>
    Task DetachJobAsync(Guid jobId, CancellationToken cancellationToken = default);
}
