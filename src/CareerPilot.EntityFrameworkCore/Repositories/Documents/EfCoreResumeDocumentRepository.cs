using CareerPilot.Entities.Documents;
using CareerPilot.EntityFrameworkCore;
using CareerPilot.Repositories.Documents;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Repositories.Documents;

public sealed class EfCoreResumeDocumentRepository(
    IDbContextProvider<ICareerPilotDbContext> dbContextProvider,
    IDataFilter<IMultiTenant> multiTenantFilter)
    : EfCoreRepository<ICareerPilotDbContext, ResumeDocument, Guid>(dbContextProvider), IResumeDocumentRepository
{
    public async Task<ResumeDocument?> FindOwnedAsync(Guid documentId, Guid userId, CancellationToken cancellationToken = default)
    {
        using (multiTenantFilter.Disable())
        {
            return await (await GetQueryableAsync()).FirstOrDefaultAsync(
                document => document.Id == documentId && document.UserId == userId && document.TenantId == null,
                GetCancellationToken(cancellationToken));
        }
    }

    public async Task<List<ResumeDocument>> GetListOwnedAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        using (multiTenantFilter.Disable())
        {
            return await (await GetQueryableAsync())
                .Where(document => document.UserId == userId && document.TenantId == null)
                .OrderByDescending(document => document.UploadedAt)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }
    }

    public async Task<ResumeDocument?> FindByIdAsync(Guid documentId, CancellationToken cancellationToken = default) =>
        await (await GetQueryableAsync()).FirstOrDefaultAsync(
            document => document.Id == documentId,
            GetCancellationToken(cancellationToken));
}
