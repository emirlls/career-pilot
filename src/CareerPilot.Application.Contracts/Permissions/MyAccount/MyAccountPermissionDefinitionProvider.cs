using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.MyAccount;

public class MyAccountPermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            MyAccountPermissions.GroupName,
            MyAccountPermissions.Default,
            MyAccountPermissions.Manage
        );
    }
}
