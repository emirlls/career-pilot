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

public class EfCoreCandidateEvaluationRepository
    : EfCoreRepository<ICareerPilotDbContext, CandidateEvaluation, Guid>, ICandidateEvaluationRepository
{
    public EfCoreCandidateEvaluationRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<CandidateEvaluation?> FindByEntryAndEvaluatorAsync(
        Guid pipelineEntryId,
        Guid evaluatorUserId,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(e => e.PipelineEntryId == pipelineEntryId && e.EvaluatorUserId == evaluatorUserId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<CandidateEvaluation>> GetListByEntryAsync(Guid pipelineEntryId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(e => e.PipelineEntryId == pipelineEntryId)
            .OrderBy(e => e.CreationTime)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<CandidateEvaluation>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(e => e.CandidateId == candidateId)
            .OrderBy(e => e.CreationTime)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
