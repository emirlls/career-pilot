using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Talent;
using Volo.Abp.Domain.Repositories;

namespace CareerPilot.Repositories.Talent;

public interface ICandidateFitScoreRepository : IRepository<CandidateFitScore, Guid>
{
    Task<List<CandidateFitScore>> GetListByJobAsync(Guid jobId, CancellationToken cancellationToken = default);
}
