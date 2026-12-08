using CareerPilot.Constants;

namespace CareerPilot.Permissions.MyAccount;

public static class MyAccountPermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.MyAccount";

    /// <summary>See the own onboarding state and consents.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Give or withdraw consents, deactivate the account and delete the own personal data.</summary>
    public const string Manage = $"{GroupName}.{PermissionTypes.Manage}";
}
