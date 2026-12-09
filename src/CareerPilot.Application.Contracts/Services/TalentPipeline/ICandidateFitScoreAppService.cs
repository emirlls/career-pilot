using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.TalentPipeline;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.TalentPipeline;

/// <summary>AI fit scores of the candidates in a company posting's pipeline, computed once and stored.</summary>
public interface ICandidateFitScoreAppService : IApplicationService
{
    /// <summary>The stored scores of the posting's pipeline; computes nothing.</summary>
    Task<List<CandidateFitScoreDto>> GetListAsync(Guid jobId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Scores the pipeline's candidates that have no current score (a candidate needs an approved resume) and returns
    /// all stored scores. Scores that are still current are not computed again.
    /// </summary>
    Task<List<CandidateFitScoreDto>> ScoreAsync(Guid jobId, CancellationToken cancellationToken = default);
}
