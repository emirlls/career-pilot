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
using CareerPilot.Enums;
using CareerPilot.Extensions;

namespace CareerPilot.Repositories.Talent;

public class EfCorePipelineEntryRepository : EfCoreRepository<ICareerPilotDbContext, PipelineEntry, Guid>, IPipelineEntryRepository
{
    public EfCorePipelineEntryRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public override async Task<IQueryable<PipelineEntry>> WithDetailsAsync()
    {
        return (await GetQueryableAsync()).IncludeDetails();
    }

    public async Task<PipelineEntry?> FindWithHistoryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .IncludeDetails()
            .FirstOrDefaultAsync(e => e.Id == id, GetCancellationToken(cancellationToken));
    }

    public async Task<PipelineEntry?> FindByCandidateAndJobAsync(Guid candidateId, Guid jobId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(e => e.CandidateId == candidateId && e.JobId == jobId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<PipelineEntry>> GetListByJobAsync(Guid jobId, PipelineStage? stage, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .IncludeDetails()
            .Where(e => e.JobId == jobId)
            .WhereIf(stage.HasValue, e => e.Stage == stage)
            .OrderByDescending(e => e.LastModificationTime ?? e.CreationTime)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<PipelineEntry>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .IncludeDetails()
            .Where(e => e.CandidateId == candidateId)
            .OrderByDescending(e => e.CreationTime)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Guid>> GetCandidateIdsByJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(e => e.JobId == jobId)
            .Select(e => e.CandidateId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
