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

    public static class AiTasks
    {
        public const string GroupName = CareerPilotPermissions.GroupName + ".AiTasks";
        public const string Read = GroupName + ".Read";
        public const string Submit = GroupName + ".Submit";
    }

    public static class ResumeDocuments
    {
        public const string GroupName = CareerPilotPermissions.GroupName + ".ResumeDocuments";
        public const string Read = GroupName + ".Read";
        public const string Upload = GroupName + ".Upload";
        public const string Delete = GroupName + ".Delete";
        public const string Parse = GroupName + ".Parse";
    }

    public static class Jobs
    {
        public const string GroupName = CareerPilotPermissions.GroupName + ".Jobs";
        public const string Read = GroupName + ".Read";
        public const string ManagePersonal = GroupName + ".ManagePersonal";
        public const string ManageCompany = GroupName + ".ManageCompany";
        public const string PublishCompany = GroupName + ".PublishCompany";
    }

    public static class Applications
    {
        public const string GroupName = CareerPilotPermissions.GroupName + ".Applications";
        public const string Read = GroupName + ".Read";
        public const string Manage = GroupName + ".Manage";
    }

    public static string[] GetPermissionsForRole(CompanyRole role) => role switch
    {
        CompanyRole.Owner =>
        [
            Memberships.Read, Memberships.Invite, Memberships.Manage,
            AiTasks.Read, AiTasks.Submit,
            Jobs.Read, Jobs.ManageCompany, Jobs.PublishCompany
        ],
        CompanyRole.Recruiter =>
        [Memberships.Read, AiTasks.Read, AiTasks.Submit, Jobs.Read, Jobs.ManageCompany, Jobs.PublishCompany],
        CompanyRole.HiringManager =>
        [Memberships.Read, AiTasks.Read, AiTasks.Submit, Jobs.Read, Jobs.ManageCompany],
        CompanyRole.CompanyViewer => [Memberships.Read],
        _ => []
    };
}
