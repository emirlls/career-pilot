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
    private readonly IIdentityRoleRepository _identityRoleRepository;
    private readonly IdentityRoleManager _identityRoleManager;
    private readonly ILookupNormalizer _lookupNormalizer;
    private readonly IPermissionDataSeeder _permissionDataSeeder;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ICurrentTenant _currentTenant;

    public IndividualRoleDataSeedContributor(
        IIdentityRoleRepository identityRoleRepository,
        IdentityRoleManager identityRoleManager,
        ILookupNormalizer lookupNormalizer,
        IPermissionDataSeeder permissionDataSeeder,
        IGuidGenerator guidGenerator,
        ICurrentTenant currentTenant
    )
    {
        _identityRoleRepository = identityRoleRepository;
        _identityRoleManager = identityRoleManager;
        _lookupNormalizer = lookupNormalizer;
        _permissionDataSeeder = permissionDataSeeder;
        _guidGenerator = guidGenerator;
        _currentTenant = currentTenant;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        // Individual users are global (host side); company tenants get permissions from memberships instead.
        if (context.TenantId is not null)
        {
            return;
        }

        using (_currentTenant.Change(null))
        {
            await EnsureRoleExistsAsync();

            await _permissionDataSeeder.SeedAsync(
                RolePermissionValueProvider.ProviderName,
                RoleConstants.IndividualRoleName,
                CareerPilotPermissions.GetIndividualPermissions()
            );
        }
    }

    private async Task EnsureRoleExistsAsync()
    {
        var normalizedName = _lookupNormalizer.NormalizeName(RoleConstants.IndividualRoleName);
        if (await _identityRoleRepository.FindByNormalizedNameAsync(normalizedName) is not null)
        {
            return;
        }

        var role = new IdentityRole(_guidGenerator.Create(), RoleConstants.IndividualRoleName)
        {
            IsDefault = true,
            IsPublic = true
        };

        (await _identityRoleManager.CreateAsync(role)).CheckErrors();
    }
}
