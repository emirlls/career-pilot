using CareerPilot.Constants;

namespace CareerPilot.Permissions.CompanyMemberships;

public static class CompanyMembershipPermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.CompanyMemberships";

    /// <summary>List the own company memberships and the members of the current company.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Invite members to the current company and revoke pending invitations.</summary>
    public const string Invite = $"{GroupName}.{PermissionTypes.Invite}";

    /// <summary>Change roles and deactivate members of the current company.</summary>
    public const string Manage = $"{GroupName}.{PermissionTypes.Manage}";
}
