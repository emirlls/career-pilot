using CareerPilot.Entities.Applications;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Repositories.Applications;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Repositories.Applications;

public sealed class EfCoreJobApplicationRepository
    : EfCoreRepository<ICareerPilotDbContext, JobApplication, Guid>, IJobApplicationRepository
{
    private readonly IDataFilter<IMultiTenant> multiTenantDataFilter;

    public EfCoreJobApplicationRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider,
        IDataFilter<IMultiTenant> multiTenantDataFilter) : base(dbContextProvider)
    {
        this.multiTenantDataFilter = multiTenantDataFilter;
    }

    public async Task<List<JobApplication>> GetOwnedListAsync(Guid userId, int skipCount, int maxResultCount,
        CancellationToken cancellationToken = default)
    {
        using (multiTenantDataFilter.Disable())
        {
            return await (await GetQueryableAsync())
                .Where(application => application.TenantId == null && application.UserId == userId)
                .Include(application => application.StageHistory)
                .OrderByDescending(application => application.CreationTime)
                .Skip(skipCount).Take(maxResultCount)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<JobApplication?> FindOwnedAsync(Guid applicationId, Guid userId,
        CancellationToken cancellationToken = default)
    {
        using (multiTenantDataFilter.Disable())
        {
            return await (await GetQueryableAsync())
                .Where(application => application.TenantId == null && application.UserId == userId)
                .Include(application => application.StageHistory)
                .FirstOrDefaultAsync(application => application.Id == applicationId,
                    GetCancellationToken(cancellationToken));
        }
    }
}
