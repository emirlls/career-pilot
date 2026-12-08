using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Talent;

public interface IPipelineEntryRepository : IRepository<PipelineEntry, Guid>
{
    Task<PipelineEntry?> FindWithHistoryAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PipelineEntry?> FindByCandidateAndJobAsync(Guid candidateId, Guid jobId, CancellationToken cancellationToken = default);

    Task<List<PipelineEntry>> GetListByJobAsync(Guid jobId, PipelineStage? stage, CancellationToken cancellationToken = default);

    Task<List<PipelineEntry>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default);

    Task<List<Guid>> GetCandidateIdsByJobAsync(Guid jobId, CancellationToken cancellationToken = default);
}
