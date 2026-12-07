using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.Documents;

public class ResumeDocumentPermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            ResumeDocumentPermissions.GroupName,
            ResumeDocumentPermissions.Default,
            ResumeDocumentPermissions.Upload,
            ResumeDocumentPermissions.Delete,
            ResumeDocumentPermissions.Parse
        );
    }
}
