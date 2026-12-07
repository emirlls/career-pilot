using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Permissions;
using Microsoft.AspNetCore.Identity;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;
using Volo.Abp.Uow;
using IdentityRole = Volo.Abp.Identity.IdentityRole;

namespace CareerPilot.Data;

/// <summary>
/// Creates the default <c>individual</c> role (assigned to everyone who registers) and grants it the personal
/// career permissions. Company permissions are granted per tenant from the member's company role, and
/// administration permissions stay with the <c>admin</c> role. Re-running is safe: missing grants are added.
/// </summary>
public class IndividualRoleDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IIdentityRoleRepository _iIdentityRoleRepository;
    private readonly IdentityRoleManager _identityRoleManager;
    private readonly ILookupNormalizer _iLookupNormalizer;
    private readonly IPermissionDataSeeder _iPermissionDataSeeder;
    private readonly IGuidGenerator _iGuidGenerator;
    private readonly ICurrentTenant _iCurrentTenant;

    public IndividualRoleDataSeedContributor(
        IIdentityRoleRepository identityRoleRepository,
        IdentityRoleManager identityRoleManager,
        ILookupNormalizer lookupNormalizer,
        IPermissionDataSeeder permissionDataSeeder,
        IGuidGenerator guidGenerator,
        ICurrentTenant currentTenant
    )
    {
        _iIdentityRoleRepository = identityRoleRepository;
        _identityRoleManager = identityRoleManager;
        _iLookupNormalizer = lookupNormalizer;
        _iPermissionDataSeeder = permissionDataSeeder;
        _iGuidGenerator = guidGenerator;
        _iCurrentTenant = currentTenant;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        // Individual users are global (host side); company tenants get permissions from memberships instead.
        if (context.TenantId is not null)
        {
            return;
        }

        using (_iCurrentTenant.Change(null))
        {
            await EnsureRoleExistsAsync();

            await _iPermissionDataSeeder.SeedAsync(
                RolePermissionValueProvider.ProviderName,
                RoleConstants.IndividualRoleName,
                CareerPilotPermissions.GetIndividualPermissions()
            );
        }
    }

    private async Task EnsureRoleExistsAsync()
    {
        var normalizedName = _iLookupNormalizer.NormalizeName(RoleConstants.IndividualRoleName);
        if (await _iIdentityRoleRepository.FindByNormalizedNameAsync(normalizedName) is not null)
        {
            return;
        }

        var role = new IdentityRole(_iGuidGenerator.Create(), RoleConstants.IndividualRoleName)
        {
            IsDefault = true,
            IsPublic = true
        };

        (await _identityRoleManager.CreateAsync(role)).CheckErrors();
    }
}
