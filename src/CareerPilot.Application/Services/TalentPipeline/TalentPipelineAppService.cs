using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Profiles.TalentPipeline;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Talent;
using CareerPilot.Talent;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;

namespace CareerPilot.Services.TalentPipeline;

[Authorize]
public class TalentPipelineAppService : CareerPilotAppService, ITalentPipelineAppService
{
    private readonly IPipelineEntryRepository _pipelineEntryRepository;
    private readonly ICandidateEvaluationRepository _candidateEvaluationRepository;
    private readonly IJobRepository _jobRepository;
    private readonly TalentContext _talentContext;
    private readonly TalentPipelineMapper _talentPipelineMapper;

    public TalentPipelineAppService(
        IPipelineEntryRepository pipelineEntryRepository,
        ICandidateEvaluationRepository candidateEvaluationRepository,
        IJobRepository jobRepository,
        TalentContext talentContext,
        TalentPipelineMapper talentPipelineMapper
    )
    {
        _pipelineEntryRepository = pipelineEntryRepository;
        _candidateEvaluationRepository = candidateEvaluationRepository;
        _jobRepository = jobRepository;
        _talentContext = talentContext;
        _talentPipelineMapper = talentPipelineMapper;
    }

    [Authorize(CandidatePermissions.ManagePipeline)]
    public async Task<PipelineEntryDto> AddAsync(PipelineEntryCreateDto input, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = await _talentContext.GetCandidateAsync(input.CandidateId, cancellationToken);
        candidate.EnsureActive();
        var job = await GetCompanyJobAsync(input.JobId, cancellationToken);
        if (await _pipelineEntryRepository.FindByCandidateAndJobAsync(candidate.Id, job.Id, cancellationToken) is not null)
        {
            throw new BusinessException(ExceptionCodes.Pipeline.AlreadyExists);
        }

        var entry = new PipelineEntry(
            GuidGenerator.Create(), GuidGenerator.Create(), actor.TenantId, candidate.Id, job.Id, input.Stage, actor.UserId, Clock.Now, input.Note);
        await _pipelineEntryRepository.InsertAsync(entry, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(
            actor, candidate.Id, TalentAuditAction.AddedToPipeline, entry.Id, entry.Stage.ToString(), cancellationToken);

        return _talentPipelineMapper.ToDto(entry);
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<PipelineEntryDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        return _talentPipelineMapper.ToDto(await GetEntryAsync(id, cancellationToken));
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<List<PipelineEntryDto>> GetListByJobAsync(
        Guid jobId,
        PipelineEntryListInput input,
        CancellationToken cancellationToken = default
    )
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var job = await GetCompanyJobAsync(jobId, cancellationToken);
        var entries = await _pipelineEntryRepository.GetListByJobAsync(job.Id, input.Stage, cancellationToken);

        return entries.Select(_talentPipelineMapper.ToDto).ToList();
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<List<PipelineEntryDto>> GetListByCandidateAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = await _talentContext.GetCandidateAsync(candidateId, cancellationToken);
        var entries = await _pipelineEntryRepository.GetListByCandidateAsync(candidate.Id, cancellationToken);

        return entries.Select(_talentPipelineMapper.ToDto).ToList();
    }

    [Authorize(CandidatePermissions.ManagePipeline)]
    public async Task<PipelineEntryDto> ChangeStageAsync(Guid id, PipelineStageUpdateDto input, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var entry = await GetEntryAsync(id, cancellationToken);
        var previous = entry.Stage;
        entry.ChangeStage(GuidGenerator.Create(), input.Stage, actor.UserId, Clock.Now, input.Note);
        await _pipelineEntryRepository.UpdateAsync(entry, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(
            actor, entry.CandidateId, TalentAuditAction.StageChanged, entry.Id, $"{previous}->{entry.Stage}", cancellationToken);

        return _talentPipelineMapper.ToDto(entry);
    }

    [Authorize(CandidatePermissions.ManagePipeline)]
    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var entry = await GetEntryAsync(id, cancellationToken);
        await _candidateEvaluationRepository.DeleteManyAsync(
            await _candidateEvaluationRepository.GetListByEntryAsync(entry.Id, cancellationToken), autoSave: true, cancellationToken);
        await _pipelineEntryRepository.DeleteAsync(entry, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(
            actor, entry.CandidateId, TalentAuditAction.RemovedFromPipeline, entry.Id, entry.Stage.ToString(), cancellationToken);
    }

    [Authorize(CandidatePermissions.Evaluate)]
    public async Task<CandidateEvaluationDto> SaveEvaluationAsync(
        Guid id,
        CandidateEvaluationSaveDto input,
        CancellationToken cancellationToken = default
    )
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var entry = await GetEntryAsync(id, cancellationToken);
        var criteria = (input.Criteria ?? []).Select(_talentPipelineMapper.ToCriterion).ToList();
        var evaluation = await _candidateEvaluationRepository.FindByEntryAndEvaluatorAsync(entry.Id, actor.UserId, cancellationToken);
        if (evaluation is null)
        {
            evaluation = new CandidateEvaluation(
                GuidGenerator.Create(), actor.TenantId, entry, actor.UserId, input.Recommendation, input.Summary, criteria);
            await _candidateEvaluationRepository.InsertAsync(evaluation, autoSave: true, cancellationToken);
        }
        else
        {
            evaluation.Update(actor.UserId, input.Recommendation, input.Summary, criteria);
            await _candidateEvaluationRepository.UpdateAsync(evaluation, autoSave: true, cancellationToken);
        }

        await _talentContext.AuditAsync(
            actor, entry.CandidateId, TalentAuditAction.EvaluationSaved, evaluation.Id, evaluation.Recommendation.ToString(), cancellationToken);

        return _talentPipelineMapper.ToDto(evaluation);
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<List<CandidateEvaluationDto>> GetEvaluationsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var entry = await GetEntryAsync(id, cancellationToken);
        var evaluations = await _candidateEvaluationRepository.GetListByEntryAsync(entry.Id, cancellationToken);

        return evaluations.Select(_talentPipelineMapper.ToDto).ToList();
    }

    private async Task<PipelineEntry> GetEntryAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _pipelineEntryRepository.FindWithHistoryAsync(id, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Pipeline.NotFound);
    }

    /// <summary>A position of the current company (the tenant filter hides other companies' and personal jobs).</summary>
    private async Task<Job> GetCompanyJobAsync(Guid jobId, CancellationToken cancellationToken)
    {
        return await _jobRepository.FindCompanyAsync(jobId, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
    }
}
