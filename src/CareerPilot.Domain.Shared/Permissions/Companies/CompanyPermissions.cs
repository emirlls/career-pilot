using CareerPilot.Constants;

namespace CareerPilot.Permissions.Companies;

public static class CompanyPermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.Companies";

    /// <summary>View companies (platform administration).</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Start a company tenant by inviting its first owner (platform administration).</summary>
    public const string Provision = $"{GroupName}.{PermissionTypes.Provision}";
}
