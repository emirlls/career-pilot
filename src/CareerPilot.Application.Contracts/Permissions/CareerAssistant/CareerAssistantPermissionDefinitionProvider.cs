using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.CareerAssistant;

public class CareerAssistantPermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(context, CareerAssistantPermissions.GroupName, CareerAssistantPermissions.Ask);
    }
}
