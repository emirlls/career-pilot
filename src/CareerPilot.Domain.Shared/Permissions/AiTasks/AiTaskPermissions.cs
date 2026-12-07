using CareerPilot.Constants;

namespace CareerPilot.Permissions.AiTasks;

public static class AiTaskPermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.AiTasks";

    /// <summary>Read the own AI task results.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Queue AI tasks for the local model.</summary>
    public const string Submit = $"{GroupName}.{PermissionTypes.Submit}";
}
