using System;
using CareerPilot.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Talent;

/// <summary>
/// A recruiter's note about a candidate. The author (creator) and every change keep their actor and time; only the
/// author edits or deletes it, and a deleted note is kept (soft deleted) until the candidate is erased.
/// </summary>
public class CandidateNote : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid CandidateId { get; private set; }
    public Guid AuthorUserId { get; private set; }
    public string Content { get; private set; } = default!;

    /// <summary>
    /// Who changed the note last. Kept explicitly: company members are host users, and ABP leaves the modifier of
    /// another tenant's record empty.
    /// </summary>
    public Guid? LastEditedByUserId { get; private set; }

    protected CandidateNote()
    {
    }

    public CandidateNote(Guid id, Guid tenantId, Guid candidateId, Guid authorUserId, string content) : base(id)
    {
        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        CandidateId = Check.NotDefaultOrNull<Guid>(candidateId, nameof(candidateId));
        AuthorUserId = Check.NotDefaultOrNull<Guid>(authorUserId, nameof(authorUserId));
        SetContent(content);
    }

    public void Update(Guid actorUserId, string content)
    {
        EnsureAuthor(actorUserId);
        SetContent(content);
        LastEditedByUserId = actorUserId;
    }

    public void EnsureAuthor(Guid actorUserId)
    {
        if (actorUserId != AuthorUserId)
        {
            throw new BusinessException(ExceptionCodes.CandidateNote.AuthorRequired);
        }
    }

    private void SetContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content) || content.Trim().Length > TalentConstants.NoteContentMaxLength)
        {
            throw new BusinessException(ExceptionCodes.CandidateNote.InvalidInput);
        }

        Content = content.Trim();
    }
}
