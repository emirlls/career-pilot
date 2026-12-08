using CareerPilot.Constants;

namespace CareerPilot.Permissions.InterviewPractices;

public static class InterviewPracticePermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.InterviewPractices";

    /// <summary>View the user's own interview practices.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Start practices, answer questions and delete practices.</summary>
    public const string Manage = $"{GroupName}.{PermissionTypes.Manage}";
}
