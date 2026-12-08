using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using Volo.Abp;
using Volo.Abp.TenantManagement;

namespace CareerPilot.Services.Platform;

/// <summary>
/// Base of the platform administration services. They run on the host side only and read every tenant; changes to a
/// company's data are made inside that company's tenant, through the same domain rules its members go through.
/// </summary>
public abstract class PlatformAppService : CareerPilotAppService
{
    protected ITenantRepository TenantRepository => LazyServiceProvider.LazyGetRequiredService<ITenantRepository>();

    protected void EnsureHostContext()
    {
        if (CurrentTenant.Id is not null)
        {
            throw new BusinessException(ExceptionCodes.Platform.HostRequired);
        }
    }

    protected async Task<Tenant> GetCompanyAsync(Guid id, CancellationToken cancellationToken)
    {
        return await TenantRepository.FindAsync(id, includeDetails: false, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Platform.CompanyNotFound);
    }

    /// <summary>Names of the given companies; a deleted company is left out.</summary>
    protected async Task<Dictionary<Guid, string>> GetCompanyNamesAsync(
        IEnumerable<Guid?> tenantIds,
        CancellationToken cancellationToken
    )
    {
        var names = new Dictionary<Guid, string>();
        foreach (var tenantId in tenantIds.OfType<Guid>().Distinct())
        {
            var tenant = await TenantRepository.FindAsync(tenantId, includeDetails: false, cancellationToken);
            if (tenant is not null)
            {
                names[tenantId] = tenant.Name;
            }
        }

        return names;
    }
}
