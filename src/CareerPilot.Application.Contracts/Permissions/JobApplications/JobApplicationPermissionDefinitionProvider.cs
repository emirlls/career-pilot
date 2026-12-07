using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.JobApplications;

public class JobApplicationPermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            JobApplicationPermissions.GroupName,
            JobApplicationPermissions.Default,
            JobApplicationPermissions.Manage
        );
    }
}
