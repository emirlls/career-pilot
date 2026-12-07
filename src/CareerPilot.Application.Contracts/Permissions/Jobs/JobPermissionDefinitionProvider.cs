using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.Jobs;

public class JobPermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            JobPermissions.GroupName,
            JobPermissions.Default,
            JobPermissions.ManagePersonal,
            JobPermissions.ManageCompany,
            JobPermissions.PublishCompany
        );
    }
}
