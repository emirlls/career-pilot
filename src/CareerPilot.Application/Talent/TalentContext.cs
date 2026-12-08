using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Managers.Companies;
using CareerPilot.Managers.Talent;
using CareerPilot.Repositories.Talent;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Users;

namespace CareerPilot.Talent;

/// <summary>
/// The checks every TalentMatch call starts with: an active member of the current company acts, records are read
/// through the tenant filter, and the action is written to the audit trail.
/// </summary>
public class TalentContext : ITransientDependency
{
    private readonly CompanyAccessManager _companyAccessManager;
    private readonly TalentAuditManager _talentAuditManager;
    private readonly ICandidateRepository _candidateRepository;
    private readonly ICurrentUser _currentUser;

    public TalentContext(
        CompanyAccessManager companyAccessManager,
        TalentAuditManager talentAuditManager,
        ICandidateRepository candidateRepository,
        ICurrentUser currentUser
    )
    {
        _companyAccessManager = companyAccessManager;
        _talentAuditManager = talentAuditManager;
        _candidateRepository = candidateRepository;
        _currentUser = currentUser;
    }

    public async Task<TalentActor> EnsureMemberAsync(CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.GetId();
        var tenantId = await _companyAccessManager.EnsureActiveMemberAsync(userId, cancellationToken);
        return new TalentActor(tenantId, userId);
    }

    public async Task<Candidate> GetCandidateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _candidateRepository.FindAsync(id, cancellationToken: cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Candidate.NotFound);
    }

    public async Task AuditAsync(
        TalentActor actor,
        Guid? candidateId,
        TalentAuditAction action,
        Guid? targetId = null,
        string? details = null,
        CancellationToken cancellationToken = default
    )
    {
        await _talentAuditManager.RecordAsync(actor.TenantId, candidateId, actor.UserId, action, targetId, details, cancellationToken);
    }
}

public sealed record TalentActor(Guid TenantId, Guid UserId);
