using Volo.Abp.Authorization.Permissions;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Permissions.Platform;

/// <summary>Host side only: a company member can never be granted platform administration.</summary>
public class PlatformPermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var root = AddFeature(
            context,
            PlatformPermissions.GroupName,
            PlatformPermissions.Default,
            PlatformPermissions.Manage,
            PlatformPermissions.Delete
        );

        root.MultiTenancySide = MultiTenancySides.Host;
        foreach (var child in root.Children)
        {
            child.MultiTenancySide = MultiTenancySides.Host;
        }
    }
}
