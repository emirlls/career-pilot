using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Entities.Jobs;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Repositories.Talent;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.Talent;

/// <summary>
/// Brings a user who applies to a published posting into the company's talent pool: one candidate per applicant,
/// a copy of the shared resume in the company's own storage, analysed and approved like any other, and an entry in
/// the posting's pipeline. Call inside the posting's tenant.
/// </summary>
public class JobApplicantManager : DomainService
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IPipelineEntryRepository _pipelineEntryRepository;
    private readonly CandidateManager _candidateManager;
    private readonly TalentAuditManager _talentAuditManager;

    public JobApplicantManager(
        ICandidateRepository candidateRepository,
        IPipelineEntryRepository pipelineEntryRepository,
        CandidateManager candidateManager,
        TalentAuditManager talentAuditManager
    )
    {
        _candidateRepository = candidateRepository;
        _pipelineEntryRepository = pipelineEntryRepository;
        _candidateManager = candidateManager;
        _talentAuditManager = talentAuditManager;
    }

    public async Task<PipelineEntry> AddAsync(
        Job job,
        Guid applicantUserId,
        string fullName,
        string? email,
        string resumeFileName,
        Stream resumeContent,
        CancellationToken cancellationToken = default
    )
    {
        var tenantId = job.TenantId ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
        var candidate = await GetOrCreateCandidateAsync(tenantId, applicantUserId, fullName, email, cancellationToken);
        if (await _pipelineEntryRepository.FindByCandidateAndJobAsync(candidate.Id, job.Id, cancellationToken) is not null)
        {
            throw new BusinessException(ExceptionCodes.JobApplication.AlreadyApplied);
        }

        await _candidateManager.UploadResumeAsync(candidate, resumeFileName, resumeContent, applicantUserId, cancellationToken);

        var entry = new PipelineEntry(
            GuidGenerator.Create(), GuidGenerator.Create(), tenantId, candidate.Id, job.Id, PipelineStage.Sourced, applicantUserId, Clock.Now, note: null);
        await _pipelineEntryRepository.InsertAsync(entry, autoSave: true, cancellationToken);
        await _talentAuditManager.RecordAsync(
            tenantId, candidate.Id, applicantUserId, TalentAuditAction.Applied, entry.Id, cancellationToken: cancellationToken);

        return entry;
    }

    /// <summary>An applicant the company archived comes back to the active pool by applying again.</summary>
    private async Task<Candidate> GetOrCreateCandidateAsync(
        Guid tenantId,
        Guid applicantUserId,
        string fullName,
        string? email,
        CancellationToken cancellationToken
    )
    {
        var candidate = await _candidateRepository.FindByApplicantAsync(applicantUserId, cancellationToken);
        if (candidate is not null)
        {
            if (candidate.Status == CandidateStatus.Archived)
            {
                candidate.Restore();
                await _candidateRepository.UpdateAsync(candidate, autoSave: true, cancellationToken);
            }

            return candidate;
        }

        candidate = new Candidate(
            GuidGenerator.Create(), tenantId, fullName, email, null, null, null, CandidateSource.Applied, null, null);
        candidate.LinkApplicant(applicantUserId);
        return await _candidateRepository.InsertAsync(candidate, autoSave: true, cancellationToken);
    }
}
