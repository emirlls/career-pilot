using CareerPilot.Constants;
using CareerPilot.Permissions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace CareerPilot.Permissions;

public sealed class CareerPilotPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(CareerPilotPermissions.GroupName, L(LocalizationKeys.Permissions.CareerPilot));
        var profiles = group.AddPermission(
            CareerPilotPermissions.Profiles.GroupName,
            L(LocalizationKeys.Permissions.Profiles));
        profiles.AddChild(CareerPilotPermissions.Profiles.Read, L(LocalizationKeys.Permissions.ProfilesRead));
        profiles.AddChild(CareerPilotPermissions.Profiles.Update, L(LocalizationKeys.Permissions.ProfilesUpdate));

        var memberships = group.AddPermission(
            CareerPilotPermissions.Memberships.GroupName,
            L(LocalizationKeys.Permissions.Memberships));
        memberships.AddChild(CareerPilotPermissions.Memberships.Read, L(LocalizationKeys.Permissions.MembershipsRead));
        memberships.AddChild(CareerPilotPermissions.Memberships.Invite, L(LocalizationKeys.Permissions.MembershipsInvite));
        memberships.AddChild(CareerPilotPermissions.Memberships.Manage, L(LocalizationKeys.Permissions.MembershipsManage));
        group.AddPermission(CareerPilotPermissions.Companies.Provision, L(LocalizationKeys.Permissions.CompaniesProvision));
    }

    private static LocalizableString L(string name) => LocalizableString.Create<CareerPilotResource>(name);
}
