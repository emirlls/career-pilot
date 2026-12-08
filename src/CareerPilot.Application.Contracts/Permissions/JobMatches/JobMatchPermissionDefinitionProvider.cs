using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.JobMatches;

public class JobMatchPermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(context, JobMatchPermissions.GroupName, JobMatchPermissions.Default, JobMatchPermissions.Create);
    }
}
