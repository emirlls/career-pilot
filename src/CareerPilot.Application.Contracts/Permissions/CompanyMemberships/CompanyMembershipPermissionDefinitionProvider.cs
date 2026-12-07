using Volo.Abp.Authorization.Permissions;

namespace CareerPilot.Permissions.CompanyMemberships;

public class CompanyMembershipPermissionDefinitionProvider : CareerPilotPermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            CompanyMembershipPermissions.GroupName,
            CompanyMembershipPermissions.Default,
            CompanyMembershipPermissions.Invite,
            CompanyMembershipPermissions.Manage
        );
    }
}
