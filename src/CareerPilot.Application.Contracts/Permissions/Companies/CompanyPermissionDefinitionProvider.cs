using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.Companies;

public class CompanyPermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            CompanyPermissions.GroupName,
            CompanyPermissions.Default,
            CompanyPermissions.Provision
        );
    }
}
