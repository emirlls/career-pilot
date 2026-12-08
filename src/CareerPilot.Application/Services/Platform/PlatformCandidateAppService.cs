using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Platform;
using CareerPilot.Entities.Talent;
using CareerPilot.Managers.Talent;
using CareerPilot.Permissions.Platform;
using CareerPilot.Profiles.Platform;
using CareerPilot.Repositories.Talent;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Content;

namespace CareerPilot.Services.Platform;

/// <summary>The candidate pools of every company; reads and changes happen inside the candidate's company.</summary>
[Authorize(PlatformPermissions.Default)]
public class PlatformCandidateAppService : PlatformAppService, IPlatformCandidateAppService
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly ICandidateResumeRepository _candidateResumeRepository;
    private readonly CandidateManager _candidateManager;
    private readonly PlatformMapper _platformMapper;

    public PlatformCandidateAppService(
        ICandidateRepository candidateRepository,
        ICandidateResumeRepository candidateResumeRepository,
        CandidateManager candidateManager,
        PlatformMapper platformMapper
    )
    {
        _candidateRepository = candidateRepository;
        _candidateResumeRepository = candidateResumeRepository;
        _candidateManager = candidateManager;
        _platformMapper = platformMapper;
    }

    public async Task<PagedResultDto<PlatformCandidateDto>> GetListAsync(
        PlatformCandidateListInput input,
        CancellationToken cancellationToken = default
    )
    {
        EnsureHostContext();
        var totalCount = await _candidateRepository.GetCountAcrossTenantsAsync(input.Filter, input.TenantId, cancellationToken);
        var candidates = await _candidateRepository.GetListAcrossTenantsAsync(
            input.Filter, input.TenantId, input.SkipCount, input.MaxResultCount, cancellationToken);
        var companyNames = await GetCompanyNamesAsync(candidates.Select(c => c.TenantId), cancellationToken);

        return new PagedResultDto<PlatformCandidateDto>(
            totalCount,
            candidates.Select(c => _platformMapper.ToDto(c, companyNames.GetValueOrDefault(c.TenantId!.Value))).ToList()
        );
    }

    public async Task<List<PlatformCandidateResumeDto>> GetResumesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var candidate = await GetCandidateAsync(id, cancellationToken);

        using (CurrentTenant.Change(candidate.TenantId))
        {
            var resumes = await _candidateResumeRepository.GetListByCandidateAsync(candidate.Id, cancellationToken);
            return resumes.Select(_platformMapper.ToDto).ToList();
        }
    }

    public async Task<IRemoteStreamContent> GetResumeFileAsync(Guid id, Guid resumeId, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var candidate = await GetCandidateAsync(id, cancellationToken);

        using (CurrentTenant.Change(candidate.TenantId))
        {
            var resume = await _candidateResumeRepository.FindOfCandidateAsync(resumeId, candidate.Id, cancellationToken)
                         ?? throw new BusinessException(ExceptionCodes.CandidateResume.NotFound);
            var file = await _candidateManager.GetFileAsync(resume, cancellationToken);

            return new RemoteStreamContent(file.Content, file.FileName, file.ContentType);
        }
    }

    [Authorize(PlatformPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var candidate = await GetCandidateAsync(id, cancellationToken);

        using (CurrentTenant.Change(candidate.TenantId))
        {
            await _candidateManager.EraseAsync(candidate, cancellationToken);
        }
    }

    private async Task<Candidate> GetCandidateAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _candidateRepository.FindAcrossTenantsAsync(id, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Candidate.NotFound);
    }
}
