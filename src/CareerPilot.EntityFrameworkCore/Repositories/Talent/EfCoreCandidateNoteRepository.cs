using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Talent;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.Talent;

public class EfCoreCandidateNoteRepository : EfCoreRepository<ICareerPilotDbContext, CandidateNote, Guid>, ICandidateNoteRepository
{
    public EfCoreCandidateNoteRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<CandidateNote?> FindOfCandidateAsync(Guid id, Guid candidateId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(n => n.Id == id && n.CandidateId == candidateId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<CandidateNote>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(n => n.CandidateId == candidateId)
            .OrderByDescending(n => n.CreationTime)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    /// <remarks>Ignores the soft-delete filter; the candidate id already belongs to one tenant.</remarks>
    public async Task<int> HardDeleteByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .IgnoreQueryFilters()
            .Where(n => n.CandidateId == candidateId)
            .ExecuteDeleteAsync(GetCancellationToken(cancellationToken));
    }
}
