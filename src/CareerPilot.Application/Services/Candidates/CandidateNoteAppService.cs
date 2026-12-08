using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Profiles.Candidates;
using CareerPilot.Repositories.Talent;
using CareerPilot.Talent;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;

namespace CareerPilot.Services.Candidates;

[Authorize]
public class CandidateNoteAppService : CareerPilotAppService, ICandidateNoteAppService
{
    private readonly ICandidateNoteRepository _candidateNoteRepository;
    private readonly TalentContext _talentContext;
    private readonly CandidateMapper _candidateMapper;

    public CandidateNoteAppService(ICandidateNoteRepository candidateNoteRepository, TalentContext talentContext, CandidateMapper candidateMapper)
    {
        _candidateNoteRepository = candidateNoteRepository;
        _talentContext = talentContext;
        _candidateMapper = candidateMapper;
    }

    [Authorize(CandidatePermissions.Note)]
    public async Task<CandidateNoteDto> CreateAsync(Guid candidateId, CandidateNoteSaveDto input, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = await _talentContext.GetCandidateAsync(candidateId, cancellationToken);
        candidate.EnsureActive();
        var note = new CandidateNote(GuidGenerator.Create(), actor.TenantId, candidate.Id, actor.UserId, input.Content);
        await _candidateNoteRepository.InsertAsync(note, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(actor, candidate.Id, TalentAuditAction.NoteAdded, note.Id, cancellationToken: cancellationToken);

        return _candidateMapper.ToDto(note);
    }

    [Authorize(CandidatePermissions.Note)]
    public async Task<CandidateNoteDto> UpdateAsync(
        Guid candidateId,
        Guid id,
        CandidateNoteSaveDto input,
        CancellationToken cancellationToken = default
    )
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var note = await GetNoteAsync(candidateId, id, cancellationToken);
        note.Update(actor.UserId, input.Content);
        await _candidateNoteRepository.UpdateAsync(note, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(actor, candidateId, TalentAuditAction.NoteUpdated, note.Id, cancellationToken: cancellationToken);

        return _candidateMapper.ToDto(note);
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<List<CandidateNoteDto>> GetListAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = await _talentContext.GetCandidateAsync(candidateId, cancellationToken);
        var notes = await _candidateNoteRepository.GetListByCandidateAsync(candidate.Id, cancellationToken);

        return notes.Select(_candidateMapper.ToDto).ToList();
    }

    [Authorize(CandidatePermissions.Note)]
    public async Task DeleteAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var note = await GetNoteAsync(candidateId, id, cancellationToken);
        note.EnsureAuthor(actor.UserId);
        await _candidateNoteRepository.DeleteAsync(note, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(actor, candidateId, TalentAuditAction.NoteDeleted, note.Id, cancellationToken: cancellationToken);
    }

    private async Task<CandidateNote> GetNoteAsync(Guid candidateId, Guid id, CancellationToken cancellationToken)
    {
        var candidate = await _talentContext.GetCandidateAsync(candidateId, cancellationToken);
        return await _candidateNoteRepository.FindOfCandidateAsync(id, candidate.Id, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.CandidateNote.NotFound);
    }
}
