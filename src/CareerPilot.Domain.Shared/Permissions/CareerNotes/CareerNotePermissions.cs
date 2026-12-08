using CareerPilot.Constants;

namespace CareerPilot.Permissions.CareerNotes;

public static class CareerNotePermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.CareerNotes";

    /// <summary>View the user's own career notes.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Create, edit and delete the user's own career notes.</summary>
    public const string Manage = $"{GroupName}.{PermissionTypes.Manage}";
}
