using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Managers.Talent;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Profiles.Candidates;
using CareerPilot.Repositories.Talent;
using CareerPilot.Talent;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;

namespace CareerPilot.Services.Candidates;

[Authorize]
public class CandidateAppService : CareerPilotAppService, ICandidateAppService
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly ITalentAuditEntryRepository _talentAuditEntryRepository;
    private readonly CandidateManager _candidateManager;
    private readonly TalentContext _talentContext;
    private readonly CandidateMapper _candidateMapper;

    public CandidateAppService(
        ICandidateRepository candidateRepository,
        ITalentAuditEntryRepository talentAuditEntryRepository,
        CandidateManager candidateManager,
        TalentContext talentContext,
        CandidateMapper candidateMapper
    )
    {
        _candidateRepository = candidateRepository;
        _talentAuditEntryRepository = talentAuditEntryRepository;
        _candidateManager = candidateManager;
        _talentContext = talentContext;
        _candidateMapper = candidateMapper;
    }

    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateDto> CreateAsync(CandidateSaveDto input, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = new Candidate(
            GuidGenerator.Create(), actor.TenantId, input.FullName, input.Email, input.Phone, input.Location, input.Headline,
            input.Source, input.SourceDetail, input.Tags);
        await _candidateRepository.InsertAsync(candidate, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(actor, candidate.Id, TalentAuditAction.CandidateCreated, cancellationToken: cancellationToken);

        return _candidateMapper.ToDto(candidate);
    }

    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateDto> UpdateAsync(Guid id, CandidateSaveDto input, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = await _talentContext.GetCandidateAsync(id, cancellationToken);
        candidate.EnsureActive();
        candidate.Update(input.FullName, input.Email, input.Phone, input.Location, input.Headline, input.Source, input.SourceDetail, input.Tags);
        await _candidateRepository.UpdateAsync(candidate, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(actor, candidate.Id, TalentAuditAction.CandidateUpdated, cancellationToken: cancellationToken);

        return _candidateMapper.ToDto(candidate);
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<CandidateDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        return _candidateMapper.ToDto(await _talentContext.GetCandidateAsync(id, cancellationToken));
    }

    [Authorize(CandidatePermissions.Default)]
    public async Task<PagedResultDto<CandidateDto>> GetListAsync(CandidateListInput input, CancellationToken cancellationToken = default)
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var filter = string.IsNullOrWhiteSpace(input.Filter) ? null : input.Filter.Trim();
        var tag = string.IsNullOrWhiteSpace(input.Tag) ? null : input.Tag.Trim();
        var totalCount = await _candidateRepository.GetCountAsync(filter, tag, input.Status, cancellationToken);
        var candidates = await _candidateRepository.GetPagedListAsync(
            filter, tag, input.Status, input.SkipCount, input.MaxResultCount, cancellationToken);

        return new PagedResultDto<CandidateDto>(totalCount, candidates.Select(_candidateMapper.ToDto).ToList());
    }

    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateDto> ArchiveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = await _talentContext.GetCandidateAsync(id, cancellationToken);
        candidate.Archive();
        await _candidateRepository.UpdateAsync(candidate, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(actor, candidate.Id, TalentAuditAction.CandidateArchived, cancellationToken: cancellationToken);

        return _candidateMapper.ToDto(candidate);
    }

    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateDto> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = await _talentContext.GetCandidateAsync(id, cancellationToken);
        candidate.Restore();
        await _candidateRepository.UpdateAsync(candidate, autoSave: true, cancellationToken);
        await _talentContext.AuditAsync(actor, candidate.Id, TalentAuditAction.CandidateRestored, cancellationToken: cancellationToken);

        return _candidateMapper.ToDto(candidate);
    }

    [Authorize(CandidatePermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var actor = await _talentContext.EnsureMemberAsync(cancellationToken);
        var candidate = await _talentContext.GetCandidateAsync(id, cancellationToken);
        await _candidateManager.EraseAsync(candidate, cancellationToken);
        await _talentContext.AuditAsync(actor, id, TalentAuditAction.CandidateDeleted, cancellationToken: cancellationToken);
    }

    /// <remarks>Also available after the candidate was erased: the trail holds no candidate content.</remarks>
    [Authorize(CandidatePermissions.ViewAudit)]
    public async Task<PagedResultDto<TalentAuditEntryDto>> GetAuditListAsync(
        Guid id,
        TalentAuditListInput input,
        CancellationToken cancellationToken = default
    )
    {
        await _talentContext.EnsureMemberAsync(cancellationToken);
        var totalCount = await _talentAuditEntryRepository.GetCountByCandidateAsync(id, cancellationToken);
        var entries = await _talentAuditEntryRepository.GetListByCandidateAsync(id, input.SkipCount, input.MaxResultCount, cancellationToken);

        return new PagedResultDto<TalentAuditEntryDto>(totalCount, entries.Select(_candidateMapper.ToDto).ToList());
    }
}
