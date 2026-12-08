using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.IndividualProfiles;

public class IndividualProfilePermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            IndividualProfilePermissions.GroupName,
            IndividualProfilePermissions.Default,
            IndividualProfilePermissions.Update
        );
    }
}
