using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.AiTasks;

public class AiTaskPermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            AiTaskPermissions.GroupName,
            AiTaskPermissions.Default,
            AiTaskPermissions.Submit
        );
    }
}
