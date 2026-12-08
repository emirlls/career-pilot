using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Entities.Interviews;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Extensions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CareerPilot.Repositories.Interviews;

public class EfCoreInterviewPracticeRepository
    : EfCoreRepository<ICareerPilotDbContext, InterviewPractice, Guid>, IInterviewPracticeRepository
{
    public EfCoreInterviewPracticeRepository(IDbContextProvider<ICareerPilotDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public override async Task<IQueryable<InterviewPractice>> WithDetailsAsync()
    {
        return (await GetQueryableAsync()).IncludeDetails();
    }

    public async Task<InterviewPractice?> FindOwnedAsync(
        Guid id,
        Guid userId,
        bool includeDetails = true,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .IncludeDetails(includeDetails)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<InterviewPractice>> GetOwnedListAsync(
        Guid userId,
        Guid? jobId,
        int skipCount,
        int maxResultCount,
        bool includeDetails = true,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .IncludeDetails(includeDetails)
            .Where(p => p.UserId == userId)
            .WhereIf(jobId.HasValue, p => p.JobId == jobId)
            .OrderByDescending(p => p.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetOwnedCountAsync(Guid userId, Guid? jobId = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(p => p.UserId == userId)
            .WhereIf(jobId.HasValue, p => p.JobId == jobId)
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<InterviewPractice?> FindByQuestionsTaskAsync(Guid aiTaskId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .IncludeDetails()
            .FirstOrDefaultAsync(p => p.QuestionsTaskId == aiTaskId, GetCancellationToken(cancellationToken));
    }

    public async Task<InterviewPractice?> FindByFeedbackTaskAsync(Guid aiTaskId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .IncludeDetails()
            .FirstOrDefaultAsync(p => p.Questions.Any(q => q.FeedbackTaskId == aiTaskId), GetCancellationToken(cancellationToken));
    }

    public async Task<List<InterviewPractice>> GetAllOwnedAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .IncludeDetails()
            .Where(p => p.UserId == userId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task DetachJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        await (await GetQueryableAsync())
            .IgnoreQueryFilters()
            .Where(p => p.JobId == jobId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.JobId, (Guid?)null), GetCancellationToken(cancellationToken));
    }
}
