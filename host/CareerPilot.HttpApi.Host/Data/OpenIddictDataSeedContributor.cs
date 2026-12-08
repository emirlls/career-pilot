using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using OpenIddict.Abstractions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Uow;

namespace CareerPilot.Data;

/// <summary>
/// Registers the API scope and the public clients that log users in with the password grant:
/// the web app and Swagger UI.
/// </summary>
public class OpenIddictDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IOpenIddictApplicationManager _iOpenIddictApplicationManager;
    private readonly IOpenIddictScopeManager _iOpenIddictScopeManager;
    private readonly IConfiguration _iConfiguration;

    public OpenIddictDataSeedContributor(
        IOpenIddictApplicationManager openIddictApplicationManager,
        IOpenIddictScopeManager openIddictScopeManager,
        IConfiguration configuration
    )
    {
        _iOpenIddictApplicationManager = openIddictApplicationManager;
        _iOpenIddictScopeManager = openIddictScopeManager;
        _iConfiguration = configuration;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        // Clients and scopes are host-level; tenant seeding (a new company) must not create them again.
        if (context.TenantId is not null)
        {
            return;
        }

        await CreateApiScopeAsync();
        await CreatePasswordClientAsync(_iConfiguration[AuthConstants.AppClientIdKey] ?? AuthConstants.DefaultAppClientId, "CareerPilot App");
        await CreatePasswordClientAsync(_iConfiguration[AuthConstants.SwaggerClientIdKey] ?? AuthConstants.DefaultSwaggerClientId, "Swagger UI");
    }

    private async Task CreateApiScopeAsync()
    {
        if (await _iOpenIddictScopeManager.FindByNameAsync(AuthConstants.Scope) is not null)
        {
            return;
        }

        await _iOpenIddictScopeManager.CreateAsync(new OpenIddictScopeDescriptor
        {
            Name = AuthConstants.Scope,
            DisplayName = "CareerPilot API",
            Resources = { AuthConstants.Audience }
        });
    }

    private async Task CreatePasswordClientAsync(string clientId, string displayName)
    {
        if (await _iOpenIddictApplicationManager.FindByClientIdAsync(clientId) is not null)
        {
            return;
        }

        await _iOpenIddictApplicationManager.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = clientId,
            DisplayName = displayName,
            ClientType = OpenIddictConstants.ClientTypes.Public,
            ConsentType = OpenIddictConstants.ConsentTypes.Implicit,
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.Endpoints.Revocation,
                OpenIddictConstants.Permissions.GrantTypes.Password,
                OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                OpenIddictConstants.Permissions.Scopes.Email,
                OpenIddictConstants.Permissions.Scopes.Profile,
                OpenIddictConstants.Permissions.Scopes.Roles,
                OpenIddictConstants.Permissions.Prefixes.Scope + OpenIddictConstants.Scopes.OfflineAccess,
                OpenIddictConstants.Permissions.Prefixes.Scope + AuthConstants.Scope
            }
        });
    }
}
