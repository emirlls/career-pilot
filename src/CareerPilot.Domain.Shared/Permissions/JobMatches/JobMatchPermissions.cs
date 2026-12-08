using CareerPilot.Constants;

namespace CareerPilot.Permissions.JobMatches;

public static class JobMatchPermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.JobMatches";

    /// <summary>View and delete the user's own resume–job matches.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Start a match of one of the user's resumes against a saved job.</summary>
    public const string Create = $"{GroupName}.{PermissionTypes.Create}";
}
