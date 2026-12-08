using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Platform;
using CareerPilot.Enums;
using CareerPilot.Permissions.Platform;
using CareerPilot.Repositories.Documents;
using CareerPilot.Repositories.JobApplications;
using CareerPilot.Repositories.Jobs;
using CareerPilot.Repositories.Talent;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Identity;

namespace CareerPilot.Services.Platform;

[Authorize(PlatformPermissions.Default)]
public class PlatformOverviewAppService : PlatformAppService, IPlatformOverviewAppService
{
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IJobRepository _jobRepository;
    private readonly ICandidateRepository _candidateRepository;
    private readonly IResumeDocumentRepository _resumeDocumentRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;

    public PlatformOverviewAppService(
        IIdentityUserRepository identityUserRepository,
        IJobRepository jobRepository,
        ICandidateRepository candidateRepository,
        IResumeDocumentRepository resumeDocumentRepository,
        IJobApplicationRepository jobApplicationRepository
    )
    {
        _identityUserRepository = identityUserRepository;
        _jobRepository = jobRepository;
        _candidateRepository = candidateRepository;
        _resumeDocumentRepository = resumeDocumentRepository;
        _jobApplicationRepository = jobApplicationRepository;
    }

    public async Task<PlatformOverviewDto> GetAsync(CancellationToken cancellationToken = default)
    {
        EnsureHostContext();
        var since = Clock.Now.AddDays(-PlatformConstants.RecentDays);

        var users = await _identityUserRepository.GetCountAsync(cancellationToken: cancellationToken);
        var inactiveUsers = await _identityUserRepository.GetCountAsync(notActive: true, cancellationToken: cancellationToken);
        var newUsers = await _identityUserRepository.GetCountAsync(minCreationTime: since, cancellationToken: cancellationToken);
        var companies = await TenantRepository.GetListAsync(includeDetails: false, cancellationToken);

        return new PlatformOverviewDto(
            users,
            users - inactiveUsers,
            newUsers,
            companies.Count,
            companies.Count(c => c.CreationTime >= since),
            await _jobRepository.GetCountAcrossTenantsAsync(null, null, isPersonal: false, null, cancellationToken),
            await _jobRepository.GetCountAcrossTenantsAsync(null, JobStatus.Published, isPersonal: false, null, cancellationToken),
            await _jobRepository.GetCountAcrossTenantsAsync(null, null, isPersonal: true, null, cancellationToken),
            await _candidateRepository.GetCountAcrossTenantsAsync(null, null, cancellationToken),
            await _resumeDocumentRepository.GetCountAsync(cancellationToken),
            await _jobApplicationRepository.GetCountAsync(cancellationToken)
        );
    }
}
