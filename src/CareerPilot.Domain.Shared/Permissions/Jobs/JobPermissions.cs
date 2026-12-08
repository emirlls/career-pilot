using CareerPilot.Constants;

namespace CareerPilot.Permissions.Jobs;

public static class JobPermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.Jobs";

    /// <summary>View personal saved jobs and the job postings of the current company.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Create, edit and delete personal saved jobs.</summary>
    public const string ManagePersonal = $"{GroupName}.{PermissionTypes.ManagePersonal}";

    /// <summary>Create, edit and close job postings of the current company.</summary>
    public const string ManageCompany = $"{GroupName}.{PermissionTypes.ManageCompany}";

    /// <summary>Publish job postings of the current company.</summary>
    public const string PublishCompany = $"{GroupName}.{PermissionTypes.PublishCompany}";
}
