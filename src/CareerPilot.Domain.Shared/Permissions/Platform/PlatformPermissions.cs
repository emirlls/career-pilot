using CareerPilot.Constants;

namespace CareerPilot.Permissions.Platform;

/// <summary>Platform administration across every company and user; granted on the host side only.</summary>
public static class PlatformPermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.Platform";

    /// <summary>View every company, user, job, candidate and their files.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Create companies, activate or deactivate users, close jobs.</summary>
    public const string Manage = $"{GroupName}.{PermissionTypes.Manage}";

    /// <summary>Delete companies, users' personal data, jobs and candidates.</summary>
    public const string Delete = $"{GroupName}.{PermissionTypes.Delete}";
}
