using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Repositories.Talent;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.Talent;

/// <summary>Writes the candidate audit trail in the caller's unit of work, so an action and its record commit together.</summary>
public class TalentAuditManager : DomainService
{
    private readonly ITalentAuditEntryRepository _talentAuditEntryRepository;

    public TalentAuditManager(ITalentAuditEntryRepository talentAuditEntryRepository)
    {
        _talentAuditEntryRepository = talentAuditEntryRepository;
    }

    public async Task RecordAsync(
        Guid tenantId,
        Guid? candidateId,
        Guid actorUserId,
        TalentAuditAction action,
        Guid? targetId = null,
        string? details = null,
        CancellationToken cancellationToken = default
    )
    {
        await _talentAuditEntryRepository.InsertAsync(
            new TalentAuditEntry(GuidGenerator.Create(), tenantId, candidateId, actorUserId, action, Clock.Now, targetId, details),
            autoSave: true,
            cancellationToken);
    }
}
