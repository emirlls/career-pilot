using CareerPilot.Constants;

namespace CareerPilot.Permissions.Candidates;

/// <summary>TalentMatch inside the current company; every use also needs an active membership of that company.</summary>
public static class CandidatePermissions
{
    public const string GroupName = $"{CareerPilotPermissions.Prefix}.Candidates";

    /// <summary>View the company's candidates, their resumes, notes, pipeline and evaluations.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Create, edit, tag and archive candidates; upload, review and approve their resumes.</summary>
    public const string Manage = $"{GroupName}.{PermissionTypes.Manage}";

    /// <summary>Erase a candidate and all of their data for good.</summary>
    public const string Delete = $"{GroupName}.{PermissionTypes.Delete}";

    /// <summary>Write notes about candidates.</summary>
    public const string Note = $"{GroupName}.{PermissionTypes.Note}";

    /// <summary>Search candidates and list them for a position.</summary>
    public const string Search = $"{GroupName}.{PermissionTypes.Search}";

    /// <summary>Add candidates to positions and move them between stages.</summary>
    public const string ManagePipeline = $"{GroupName}.{PermissionTypes.ManagePipeline}";

    /// <summary>Record one's own evaluation of a candidate for a position.</summary>
    public const string Evaluate = $"{GroupName}.{PermissionTypes.Evaluate}";

    /// <summary>Read who did what to a candidate, and when.</summary>
    public const string ViewAudit = $"{GroupName}.{PermissionTypes.ViewAudit}";
}
