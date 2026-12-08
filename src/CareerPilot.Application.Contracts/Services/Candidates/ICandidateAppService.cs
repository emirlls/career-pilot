using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Candidates;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CareerPilot.Services.Candidates;

/// <summary>The current company's candidate pool; every call needs an active membership of that company.</summary>
public interface ICandidateAppService : IApplicationService
{
    Task<CandidateDto> CreateAsync(CandidateSaveDto input, CancellationToken cancellationToken = default);

    Task<CandidateDto> UpdateAsync(Guid id, CandidateSaveDto input, CancellationToken cancellationToken = default);

    Task<CandidateDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResultDto<CandidateDto>> GetListAsync(CandidateListInput input, CancellationToken cancellationToken = default);

    Task<CandidateDto> ArchiveAsync(Guid id, CancellationToken cancellationToken = default);

    Task<CandidateDto> RestoreAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Erases the candidate with resumes, files, vectors, notes, pipeline and evaluations; the audit trail stays.</summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResultDto<TalentAuditEntryDto>> GetAuditListAsync(Guid id, TalentAuditListInput input, CancellationToken cancellationToken = default);
}
