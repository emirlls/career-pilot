using CareerPilot.Constants;

namespace CareerPilot.Permissions.CareerAssistant;

public static class CareerAssistantPermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.CareerAssistant";

    /// <summary>Ask the assistant questions answered from the user's own resume, jobs and notes.</summary>
    public const string Ask = $"{GroupName}.{PermissionTypes.Ask}";
}
