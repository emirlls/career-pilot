using CareerPilot.Entities.Documents;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Enums.Documents;
using CareerPilot.Repositories.Documents;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Repositories.Documents;

public sealed class EfCoreResumeParseRepository(
    IDbContextProvider<ICareerPilotDbContext> dbContextProvider,
    IDataFilter<IMultiTenant> multiTenantFilter)
    : EfCoreRepository<ICareerPilotDbContext, ResumeParse, Guid>(dbContextProvider), IResumeParseRepository
{
    public async Task<ResumeParse?> FindOwnedAsync(Guid parseId, Guid userId, CancellationToken cancellationToken = default)
    {
        using (multiTenantFilter.Disable())
        {
            return await (await GetQueryableAsync()).FirstOrDefaultAsync(
                parse => parse.Id == parseId && parse.UserId == userId && parse.TenantId == null,
                GetCancellationToken(cancellationToken));
        }
    }

    public async Task<ResumeParse?> FindLatestOwnedAsync(Guid documentId, Guid userId, CancellationToken cancellationToken = default)
    {
        using (multiTenantFilter.Disable())
        {
            return await (await GetQueryableAsync())
                .Where(parse => parse.ResumeDocumentId == documentId && parse.UserId == userId && parse.TenantId == null)
                .OrderByDescending(parse => parse.Version)
                .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<List<ResumeParse>> GetListOwnedByDocumentAsync(Guid documentId, Guid userId, CancellationToken cancellationToken = default)
    {
        using (multiTenantFilter.Disable())
        {
            return await (await GetQueryableAsync())
                .Where(parse => parse.ResumeDocumentId == documentId && parse.UserId == userId && parse.TenantId == null)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<ResumeParse?> FindNextPendingOrStaleAsync(
        DateTime staleBefore, DateTime now, CancellationToken cancellationToken = default) =>
        await (await GetQueryableAsync())
            .Where(parse =>
                (parse.Status == ResumeParseStatus.Pending && parse.NextAttemptAt <= now) ||
                (parse.Status == ResumeParseStatus.Processing && parse.StartedAt <= staleBefore))
            .OrderBy(parse => parse.NextAttemptAt)
            .ThenBy(parse => parse.CreationTime)
            .FirstOrDefaultAsync(GetCancellationToken(cancellationToken));
}
