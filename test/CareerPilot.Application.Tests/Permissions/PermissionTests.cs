using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Shouldly;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Xunit;

namespace CareerPilot.Permissions;

public class PermissionTests : CareerPilotApplicationTestBase
{
    public static TheoryData<Type> EndpointTypes()
    {
        var data = new TheoryData<Type>();
        var endpointTypes = typeof(CareerPilotAppService).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(CareerPilotAppService)))
            .Concat(typeof(CareerPilotController).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(CareerPilotController))))
            .Where(t => !t.IsAbstract)
            .OrderBy(t => t.FullName);

        foreach (var type in endpointTypes)
        {
            data.Add(type);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(EndpointTypes))]
    public void Every_endpoint_requires_a_defined_permission(Type endpointType)
    {
        var definedPermissions = CareerPilotPermissions.GetAll().ToHashSet();
        var typePolicies = endpointType.GetCustomAttributes<AuthorizeAttribute>().Select(a => a.Policy).ToList();

        var endpoints = endpointType
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName)
            .ToList();

        endpoints.ShouldNotBeEmpty();
        foreach (var endpoint in endpoints)
        {
            endpoint.GetCustomAttribute<AllowAnonymousAttribute>().ShouldBeNull($"{endpointType.Name}.{endpoint.Name} is anonymous.");
            var policies = endpoint.GetCustomAttributes<AuthorizeAttribute>().Select(a => a.Policy).Concat(typePolicies).ToList();

            policies.ShouldNotBeEmpty($"{endpointType.Name}.{endpoint.Name} has no permission.");
            policies.Where(policy => policy is not null).ShouldAllBe(policy => definedPermissions.Contains(policy!),
                $"{endpointType.Name}.{endpoint.Name} uses an undefined permission.");
        }
    }

    [Fact]
    public async Task Every_permission_is_defined_and_localized_in_both_languages()
    {
        var definitionManager = GetRequiredService<IPermissionDefinitionManager>();
        var localizerFactory = GetRequiredService<IStringLocalizerFactory>();

        var defined = (await definitionManager.GetPermissionsAsync())
            .Where(p => p.Name.StartsWith(CareerPilotPermissions.Prefix + "."))
            .ToList();

        defined.Select(p => p.Name).ShouldBe(CareerPilotPermissions.GetAll(), ignoreOrder: true);

        foreach (var culture in new[] { "en", "tr" })
        {
            using (CultureHelper.Use(culture))
            {
                foreach (var permission in defined)
                {
                    permission.DisplayName.Localize(localizerFactory).ResourceNotFound
                        .ShouldBeFalse($"{permission.Name} has no '{culture}' text.");
                }
            }
        }
    }
}
