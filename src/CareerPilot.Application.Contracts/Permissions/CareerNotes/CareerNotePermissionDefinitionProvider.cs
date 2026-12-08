using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.CareerNotes;

public class CareerNotePermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(context, CareerNotePermissions.GroupName, CareerNotePermissions.Default, CareerNotePermissions.Manage);
    }
}
