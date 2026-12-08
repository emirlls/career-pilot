using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.TalentPipeline;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.TalentPipeline;

/// <summary>Candidates in the company's positions. Every move is a person's decision and is kept with its actor.</summary>
public interface ITalentPipelineAppService : IApplicationService
{
    Task<PipelineEntryDto> AddAsync(PipelineEntryCreateDto input, CancellationToken cancellationToken = default);

    Task<PipelineEntryDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<PipelineEntryDto>> GetListByJobAsync(Guid jobId, PipelineEntryListInput input, CancellationToken cancellationToken = default);

    Task<List<PipelineEntryDto>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default);

    Task<PipelineEntryDto> ChangeStageAsync(Guid id, PipelineStageUpdateDto input, CancellationToken cancellationToken = default);

    /// <summary>Takes the candidate out of the position with the entry's history and evaluations.</summary>
    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Creates or replaces the caller's own evaluation.</summary>
    Task<CandidateEvaluationDto> SaveEvaluationAsync(Guid id, CandidateEvaluationSaveDto input, CancellationToken cancellationToken = default);

    Task<List<CandidateEvaluationDto>> GetEvaluationsAsync(Guid id, CancellationToken cancellationToken = default);
}
