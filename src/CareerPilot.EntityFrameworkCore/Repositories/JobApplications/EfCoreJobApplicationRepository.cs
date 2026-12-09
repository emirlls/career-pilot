using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.JobApplications;
using CareerPilot.Extensions;
using CareerPilot.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.JobApplications;

public class EfCoreJobApplicationRepository
    : EfCoreRepository<ICareerPilotDbContext, JobApplication, Guid>, IJobApplicationRepository
{
    public EfCoreJobApplicationRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public override async Task<IQueryable<JobApplication>> WithDetailsAsync()
    {
        return (await GetQueryableAsync()).IncludeDetails();
    }

    public async Task<JobApplication?> FindOwnedAsync(
        Guid id,
        Guid userId,
        bool includeDetails = true,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .IncludeDetails(includeDetails)
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<JobApplication>> GetOwnedListAsync(
        Guid userId,
        int skipCount,
        int maxResultCount,
        bool includeDetails = true,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .IncludeDetails(includeDetails)
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetOwnedCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).LongCountAsync(a => a.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<JobApplication?> FindOwnedByJobAsync(Guid userId, Guid jobId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .IncludeDetails()
            .FirstOrDefaultAsync(a => a.UserId == userId && a.JobId == jobId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<JobApplication>> GetAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .IncludeDetails()
            .Where(a => a.UserId == userId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
