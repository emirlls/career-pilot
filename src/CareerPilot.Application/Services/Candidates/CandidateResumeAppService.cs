using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Dtos.Documents;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Managers.Talent;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Profiles.Candidates;
using CareerPilot.Repositories.Matching;
using CareerPilot.Repositories.Talent;
using CareerPilot.Talent;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Content;

namespace CareerPilot.Services.Candidates;

[Authorize]
public class CandidateResumeAppService : CareerPilotAppService, ICandidateResumeAppService
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly ICandidateResumeRepository _candidateResumeRepository;
    private readonly ITextEmbeddingRepository _textEmbeddingRepository;
    private readonly CandidateManager _candidateManager;
    private readonly TalentContext _talentContext;
    private readonly CandidateMapper _candidateMapper;
    private readonly IValidator<ParsedResumeDto> _parsedResumeValidator;

    public CandidateResumeAppService(
        ICandidateRepository candidateRepository,
        ICandidateResumeRepository candidateResumeRepository,
        ITextEmbeddingRepository textEmbeddingRepository,
        CandidateManager candidateManager,
        TalentContext talentContext,
        CandidateMapper candidateMapper,
        IValidator<ParsedResumeDto> parsedResumeValidator
    )
    {
        _candidateRepository = candidateRepository;
        _candidateResumeRepository = candidateResumeRepository;
        _textEmbeddingRepository = textEmbeddingRepository;
        _candidateManager = candidateManager;
        _talentContext = talentContext;
        _candidateMapper = candidateMapper;
        _parsedResumeValidator = parsedResumeValidator;
    }

    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateResumeDto> UploadAsync(Guid candidateId, ResumeDocumentUploadDto input, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = await _talentContext.GetCandidateAsync(candidateId, cancellationToken);

        await using var content = input.File.GetStream();
        var resume = await _candidateManager.UploadResumeAsync(candidate, input.File.FileName, content, actor.UserId, cancellationToken);
        await _talentContext.AuditAsync(actor, candidate.Id, TalentAuditAction.ResumeUploaded, resume.Id, cancellationToken: cancellationToken);

        return _candidateMapper.ToDto(candidate, resume);
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<List<CandidateResumeDto>> GetListAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = await _talentContext.GetCandidateAsync(candidateId, cancellationToken);
        var resumes = await _candidateResumeRepository.GetListByCandidateAsync(candidate.Id, cancellationToken);

        return resumes.Select(r => _candidateMapper.ToDto(candidate, r)).ToList();
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<CandidateResumeDto> GetAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var (candidate, resume) = await GetResumeAsync(candidateId, id, cancellationToken);
        var extractedText = await _candidateManager.GetExtractedTextAsync(resume, cancellationToken);

        return _candidateMapper.ToDto(candidate, resume, includeContent: true, extractedText);
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<IRemoteStreamContent> GetFileAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var (candidate, resume) = await GetResumeAsync(candidateId, id, cancellationToken);
        var file = await _candidateManager.GetFileAsync(resume, cancellationToken);
        await _talentContext.AuditAsync(actor, candidate.Id, TalentAuditAction.ResumeDownloaded, resume.Id, cancellationToken: cancellationToken);

        return new RemoteStreamContent(file.Content, file.FileName, file.ContentType);
    }

    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateResumeDto> UpdateDraftAsync(
        Guid candidateId,
        Guid id,
        ResumeParseDraftUpdateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var (candidate, resume) = await GetResumeAsync(candidateId, id, cancellationToken);
        candidate.EnsureActive();
        resume.UpdateDraft(_candidateMapper.SerializeResult(input.Result));
        await _candidateResumeRepository.UpdateAsync(resume, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(actor, candidate.Id, TalentAuditAction.ResumeDraftUpdated, resume.Id, cancellationToken: cancellationToken);

        return _candidateMapper.ToDto(candidate, resume, includeContent: true);
    }

    /// <remarks>
    /// The newest approved version becomes the current resume; the vectors of the one it replaces are removed, so
    /// search never mixes two versions of the same person.
    /// </remarks>
    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateResumeDto> ApproveAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var (candidate, resume) = await GetResumeAsync(candidateId, id, cancellationToken);
        candidate.EnsureActive();

        // The model's output is validated again: an unedited draft has never been through the input validators.
        var result = _candidateMapper.DeserializeResult(resume.ParsedResultJson);
        if (result is null || !(await _parsedResumeValidator.ValidateAsync(result, cancellationToken)).IsValid)
        {
            throw new BusinessException(ExceptionCodes.CandidateResume.InvalidDraft);
        }

        resume.Approve(actor.UserId, Clock.Now);
        await _candidateResumeRepository.UpdateAsync(resume, autoSave: true, cancellationToken);
        await UseIfNewestAsync(candidate, resume, cancellationToken);
        await _talentContext.AuditAsync(actor, candidate.Id, TalentAuditAction.ResumeApproved, resume.Id, cancellationToken: cancellationToken);

        return _candidateMapper.ToDto(candidate, resume, includeContent: true);
    }

    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateResumeDto> RetryAnalysisAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var (candidate, resume) = await GetResumeAsync(candidateId, id, cancellationToken);
        candidate.EnsureActive();
        resume.RequeueParse(Clock.Now);
        await _candidateResumeRepository.UpdateAsync(resume, autoSave: true, cancellationToken);

        return _candidateMapper.ToDto(candidate, resume);
    }

    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateResumeDto> ReindexAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var (candidate, resume) = await GetResumeAsync(candidateId, id, cancellationToken);
        resume.RequeueIndex(Clock.Now);
        await _candidateResumeRepository.UpdateAsync(resume, autoSave: true, cancellationToken);

        return _candidateMapper.ToDto(candidate, resume);
    }

    private async Task UseIfNewestAsync(Candidate candidate, CandidateResume resume, CancellationToken cancellationToken)
    {
        var current = candidate.CurrentResumeId is { } currentId
            ? await _candidateResumeRepository.FindOfCandidateAsync(currentId, candidate.Id, cancellationToken)
            : null;
        if (current is not null && current.Version > resume.Version)
        {
            return;
        }

        if (current is not null && current.Id != resume.Id)
        {
            await _textEmbeddingRepository.DeleteBySourceAsync(EmbeddingSourceType.CandidateResume, current.Id, cancellationToken);
        }

        candidate.UseResume(resume.Id);
        await _candidateRepository.UpdateAsync(candidate, autoSave: true, cancellationToken);
    }

    private async Task<(Candidate Candidate, CandidateResume Resume)> GetResumeAsync(Guid candidateId, Guid id, CancellationToken cancellationToken)
    {
        var candidate = await _talentContext.GetCandidateAsync(candidateId, cancellationToken);
        var resume = await _candidateResumeRepository.FindOfCandidateAsync(id, candidate.Id, cancellationToken)
                     ?? throw new BusinessException(ExceptionCodes.CandidateResume.NotFound);
        return (candidate, resume);
    }
}
