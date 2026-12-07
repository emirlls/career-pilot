using CareerPilot.Enums.Companies;

namespace CareerPilot.Permissions;

public static class CareerPilotPermissions
{
    public const string GroupName = "CareerPilot";

    public static class Profiles
    {
        public const string GroupName = CareerPilotPermissions.GroupName + ".Profiles";
        public const string Read = GroupName + ".Read";
        public const string Update = GroupName + ".Update";
    }

    public static class Memberships
    {
        public const string GroupName = CareerPilotPermissions.GroupName + ".Memberships";
        public const string Read = GroupName + ".Read";
        public const string Invite = GroupName + ".Invite";
        public const string Manage = GroupName + ".Manage";
    }

    public static class Companies
    {
        public const string GroupName = CareerPilotPermissions.GroupName + ".Companies";
        public const string Provision = GroupName + ".Provision";
    }

    public static string[] GetPermissionsForRole(CompanyRole role) => role switch
    {
        CompanyRole.Owner => [Memberships.Read, Memberships.Invite, Memberships.Manage],
        CompanyRole.Recruiter => [Memberships.Read],
        CompanyRole.HiringManager => [Memberships.Read],
        CompanyRole.CompanyViewer => [Memberships.Read],
        _ => []
    };
}
