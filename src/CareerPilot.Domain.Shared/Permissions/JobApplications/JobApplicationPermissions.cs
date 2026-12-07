using CareerPilot.Constants;

namespace CareerPilot.Permissions.JobApplications;

public static class JobApplicationPermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.JobApplications";

    /// <summary>View the own job applications and their stage history.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Create and update the own job applications and change their stages.</summary>
    public const string Manage = $"{GroupName}.{PermissionTypes.Manage}";
}
