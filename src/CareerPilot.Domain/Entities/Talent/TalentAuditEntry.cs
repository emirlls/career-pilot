using System;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Talent;

/// <summary>
/// An append-only record of who did what to a company's candidate data, and when. It holds ids and codes only,
/// no candidate content, so it can outlive the erasure of the candidate.
/// </summary>
public class TalentAuditEntry : Entity<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid? CandidateId { get; private set; }
    public Guid ActorUserId { get; private set; }
    public TalentAuditAction Action { get; private set; }
    public DateTime OccurredAt { get; private set; }

    /// <summary>The record acted on (resume, note, pipeline entry, evaluation), when not the candidate itself.</summary>
    public Guid? TargetId { get; private set; }

    /// <summary>A short code-like detail such as a stage name or a result count; never free text from users.</summary>
    public string? Details { get; private set; }

    protected TalentAuditEntry()
    {
    }

    public TalentAuditEntry(
        Guid id,
        Guid tenantId,
        Guid? candidateId,
        Guid actorUserId,
        TalentAuditAction action,
        DateTime occurredAt,
        Guid? targetId,
        string? details
    ) : base(id)
    {
        if (!Enum.IsDefined(action))
        {
            throw new BusinessException(ExceptionCodes.Candidate.InvalidInput);
        }

        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        CandidateId = candidateId;
        ActorUserId = Check.NotDefaultOrNull<Guid>(actorUserId, nameof(actorUserId));
        Action = action;
        OccurredAt = occurredAt;
        TargetId = targetId;
        Details = details is null ? null : Check.Length(details, nameof(details), TalentConstants.AuditDetailsMaxLength);
    }
}
