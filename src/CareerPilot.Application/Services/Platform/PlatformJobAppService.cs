using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Platform;
using CareerPilot.Entities.Jobs;
using CareerPilot.Managers.Jobs;
using CareerPilot.Permissions.Platform;
using CareerPilot.Profiles.Platform;
using CareerPilot.Repositories.Jobs;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Identity;

namespace CareerPilot.Services.Platform;

/// <summary>Company jobs and the jobs individuals saved for themselves.</summary>
[Authorize(PlatformPermissions.Default)]
public class PlatformJobAppService : PlatformAppService, IPlatformJobAppService
{
    private readonly IJobRepository _jobRepository;
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly JobManager _jobManager;
    private readonly PlatformMapper _platformMapper;

    public PlatformJobAppService(
        IJobRepository jobRepository,
        IIdentityUserRepository identityUserRepository,
        JobManager jobManager,
        PlatformMapper platformMapper
    )
    {
        _jobRepository = jobRepository;
        _identityUserRepository = identityUserRepository;
        _jobManager = jobManager;
        _platformMapper = platformMapper;
    }

    public async Task<PagedResultDto<PlatformJobDto>> GetListAsync(PlatformJobListInput input, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var totalCount = await _jobRepository.GetCountAcrossTenantsAsync(
            input.Filter, input.Status, input.IsPersonal, input.TenantId, cancellationToken);
        var jobs = await _jobRepository.GetListAcrossTenantsAsync(
            input.Filter, input.Status, input.IsPersonal, input.TenantId, input.SkipCount, input.MaxResultCount, cancellationToken);

        var companyNames = await GetCompanyNamesAsync(jobs.Select(j => j.TenantId), cancellationToken);
        var ownerIds = jobs.Select(j => j.OwnerUserId).OfType<Guid>().Distinct().ToList();
        var owners = ownerIds.Count == 0
            ? []
            : (await _identityUserRepository.GetListByIdsAsync(ownerIds, cancellationToken: cancellationToken)).ToDictionary(u => u.Id, u => u.UserName);

        return new PagedResultDto<PlatformJobDto>(
            totalCount,
            jobs.Select(j => _platformMapper.ToDto(
                j,
                j.TenantId is { } tenantId ? companyNames.GetValueOrDefault(tenantId) : null,
                j.OwnerUserId is { } ownerId ? owners.GetValueOrDefault(ownerId) : null
            )).ToList()
        );
    }

    [Authorize(PlatformPermissions.Manage)]
    public async Task<PlatformJobDto> CloseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var job = await GetJobAsync(id, cancellationToken);

        using (CurrentTenant.Change(job.TenantId))
        {
            job.Close();
            await _jobRepository.UpdateAsync(job, autoSave: true, cancellationToken);
        }

        var companyNames = await GetCompanyNamesAsync([job.TenantId], cancellationToken);
        return _platformMapper.ToDto(job, job.TenantId is { } tenantId ? companyNames.GetValueOrDefault(tenantId) : null, ownerUserName: null);
    }

    [Authorize(PlatformPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var job = await GetJobAsync(id, cancellationToken);

        using (CurrentTenant.Change(job.TenantId))
        {
            await _jobManager.DeleteAsync(job, cancellationToken);
        }
    }

    private async Task<Job> GetJobAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _jobRepository.FindAcrossTenantsAsync(id, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Job.NotFound);
    }
}
