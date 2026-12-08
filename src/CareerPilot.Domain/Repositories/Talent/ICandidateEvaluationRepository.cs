using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Talent;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Talent;

public interface ICandidateEvaluationRepository : IRepository<CandidateEvaluation, Guid>
{
    Task<CandidateEvaluation?> FindByEntryAndEvaluatorAsync(Guid pipelineEntryId, Guid evaluatorUserId, CancellationToken cancellationToken = default);

    Task<List<CandidateEvaluation>> GetListByEntryAsync(Guid pipelineEntryId, CancellationToken cancellationToken = default);

    Task<List<CandidateEvaluation>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default);
}
