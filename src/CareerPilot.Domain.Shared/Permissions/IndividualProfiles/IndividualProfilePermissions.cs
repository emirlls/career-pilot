using CareerPilot.Constants;

namespace CareerPilot.Permissions.IndividualProfiles;

public static class IndividualProfilePermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.IndividualProfiles";

    /// <summary>View the own individual profile.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Create or update the own individual profile.</summary>
    public const string Update = $"{GroupName}.{PermissionTypes.Update}";
}
